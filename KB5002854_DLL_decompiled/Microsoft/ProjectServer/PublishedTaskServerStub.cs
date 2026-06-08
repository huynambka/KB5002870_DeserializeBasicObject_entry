using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Scheduling;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(PublishedTask), TargetTypeId = "{9b8dc641-8eb1-4b21-9d3d-b9b1413c6bc8}")]
internal class PublishedTaskServerStub : TaskServerStub
{
	private static string[] s_valueProperties = new string[43]
	{
		"ActualCost", "ActualFinish", "ActualStart", "ActualWork", "ActualWorkMilliseconds", "ActualWorkTimeSpan", "BudgetWork", "BudgetWorkMilliseconds", "BudgetWorkTimeSpan", "Completion",
		"ConstraintStartEnd", "ConstraintType", "Cost", "Deadline", "Duration", "DurationMilliseconds", "DurationTimeSpan", "Finish", "FinishText", "FixedCost",
		"IsActive", "IsEffortDriven", "IsLockedByManager", "IsManual", "IsMarked", "IsMilestone", "LevelingAdjustsAssignments", "LevelingCanSplit", "Name", "OutlineLevel",
		"PercentComplete", "PercentPhysicalWorkComplete", "Priority", "RemainingDuration", "RemainingDurationMilliseconds", "RemainingDurationTimeSpan", "Start", "StartText", "TaskType", "UsePercentPhysicalWorkComplete",
		"Work", "WorkMilliseconds", "WorkTimeSpan"
	};

	private static string[] s_refProperties = new string[8] { "Assignments", "Calendar", "EntityLinks", "Parent", "Predecessors", "StatusManager", "Successors", "TaskPlanLink" };

	private static Guid s_targetTypeId = new Guid("{9b8dc641-8eb1-4b21-9d3d-b9b1413c6bc8}");

	protected override Type TargetType => typeof(PublishedTask);

	protected override Type TargetBaseType => typeof(Task);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.PublishedTask";

	protected override bool HasExpandoFields => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static TaskPlanLink AddTaskPlanLink_MethodProxy(PublishedTask target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		TaskPlanLinksCreationInformation parameters = DataConverter.GetObject<TaskPlanLinksCreationInformation>(argument, proxyContext);
		return target.AddTaskPlanLink(parameters);
	}

	private static void DeleteTaskPlanLink_MethodProxy(PublishedTask target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteTaskPlanLink();
	}

	private static object GetFieldValue_MethodProxy(PublishedTask target, XmlNodeList xmlargs, ProxyContext proxyContext)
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
		if (!(target is PublishedTask target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "AddTaskPlanLink":
			isVoid = false;
			CheckBlockedMethod("AddTaskPlanLink", proxyContext);
			return AddTaskPlanLink_MethodProxy(target2, xmlargs, proxyContext);
		case "DeleteTaskPlanLink":
			isVoid = true;
			CheckBlockedMethod("DeleteTaskPlanLink", proxyContext);
			DeleteTaskPlanLink_MethodProxy(target2, xmlargs, proxyContext);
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
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PublishedTask publishedTask))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualCost":
			CheckBlockedGetProperty("ActualCost", proxyContext);
			return publishedTask.ActualCost;
		case "ActualFinish":
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			return publishedTask.ActualFinish;
		case "ActualStart":
			CheckBlockedGetProperty("ActualStart", proxyContext);
			return publishedTask.ActualStart;
		case "ActualWork":
			CheckBlockedGetProperty("ActualWork", proxyContext);
			return publishedTask.ActualWork;
		case "ActualWorkMilliseconds":
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			return publishedTask.ActualWorkMilliseconds;
		case "ActualWorkTimeSpan":
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			return publishedTask.ActualWorkTimeSpan;
		case "Assignments":
			CheckBlockedGetProperty("Assignments", proxyContext);
			return publishedTask.Assignments;
		case "BudgetWork":
			CheckBlockedGetProperty("BudgetWork", proxyContext);
			return publishedTask.BudgetWork;
		case "BudgetWorkMilliseconds":
			CheckBlockedGetProperty("BudgetWorkMilliseconds", proxyContext);
			return publishedTask.BudgetWorkMilliseconds;
		case "BudgetWorkTimeSpan":
			CheckBlockedGetProperty("BudgetWorkTimeSpan", proxyContext);
			return publishedTask.BudgetWorkTimeSpan;
		case "Calendar":
			CheckBlockedGetProperty("Calendar", proxyContext);
			return publishedTask.Calendar;
		case "Completion":
			CheckBlockedGetProperty("Completion", proxyContext);
			return publishedTask.Completion;
		case "ConstraintStartEnd":
			CheckBlockedGetProperty("ConstraintStartEnd", proxyContext);
			return publishedTask.ConstraintStartEnd;
		case "ConstraintType":
			CheckBlockedGetProperty("ConstraintType", proxyContext);
			return publishedTask.ConstraintType;
		case "Cost":
			CheckBlockedGetProperty("Cost", proxyContext);
			return publishedTask.Cost;
		case "Deadline":
			CheckBlockedGetProperty("Deadline", proxyContext);
			return publishedTask.Deadline;
		case "Duration":
			CheckBlockedGetProperty("Duration", proxyContext);
			return publishedTask.Duration;
		case "DurationMilliseconds":
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			return publishedTask.DurationMilliseconds;
		case "DurationTimeSpan":
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			return publishedTask.DurationTimeSpan;
		case "EntityLinks":
			CheckBlockedGetProperty("EntityLinks", proxyContext);
			return publishedTask.EntityLinks;
		case "Finish":
			CheckBlockedGetProperty("Finish", proxyContext);
			return publishedTask.Finish;
		case "FinishText":
			CheckBlockedGetProperty("FinishText", proxyContext);
			return publishedTask.FinishText;
		case "FixedCost":
			CheckBlockedGetProperty("FixedCost", proxyContext);
			return publishedTask.FixedCost;
		case "IsActive":
			CheckBlockedGetProperty("IsActive", proxyContext);
			return publishedTask.IsActive;
		case "IsEffortDriven":
			CheckBlockedGetProperty("IsEffortDriven", proxyContext);
			return publishedTask.IsEffortDriven;
		case "IsLockedByManager":
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			return publishedTask.IsLockedByManager;
		case "IsManual":
			CheckBlockedGetProperty("IsManual", proxyContext);
			return publishedTask.IsManual;
		case "IsMarked":
			CheckBlockedGetProperty("IsMarked", proxyContext);
			return publishedTask.IsMarked;
		case "IsMilestone":
			CheckBlockedGetProperty("IsMilestone", proxyContext);
			return publishedTask.IsMilestone;
		case "LevelingAdjustsAssignments":
			CheckBlockedGetProperty("LevelingAdjustsAssignments", proxyContext);
			return publishedTask.LevelingAdjustsAssignments;
		case "LevelingCanSplit":
			CheckBlockedGetProperty("LevelingCanSplit", proxyContext);
			return publishedTask.LevelingCanSplit;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return publishedTask.Name;
		case "OutlineLevel":
			CheckBlockedGetProperty("OutlineLevel", proxyContext);
			return publishedTask.OutlineLevel;
		case "Parent":
			CheckBlockedGetProperty("Parent", proxyContext);
			return publishedTask.Parent;
		case "PercentComplete":
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			return publishedTask.PercentComplete;
		case "PercentPhysicalWorkComplete":
			CheckBlockedGetProperty("PercentPhysicalWorkComplete", proxyContext);
			return publishedTask.PercentPhysicalWorkComplete;
		case "Predecessors":
			CheckBlockedGetProperty("Predecessors", proxyContext);
			return publishedTask.Predecessors;
		case "Priority":
			CheckBlockedGetProperty("Priority", proxyContext);
			return publishedTask.Priority;
		case "RemainingDuration":
			CheckBlockedGetProperty("RemainingDuration", proxyContext);
			return publishedTask.RemainingDuration;
		case "RemainingDurationMilliseconds":
			CheckBlockedGetProperty("RemainingDurationMilliseconds", proxyContext);
			return publishedTask.RemainingDurationMilliseconds;
		case "RemainingDurationTimeSpan":
			CheckBlockedGetProperty("RemainingDurationTimeSpan", proxyContext);
			return publishedTask.RemainingDurationTimeSpan;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return publishedTask.Start;
		case "StartText":
			CheckBlockedGetProperty("StartText", proxyContext);
			return publishedTask.StartText;
		case "StatusManager":
			CheckBlockedGetProperty("StatusManager", proxyContext);
			return publishedTask.StatusManager;
		case "Successors":
			CheckBlockedGetProperty("Successors", proxyContext);
			return publishedTask.Successors;
		case "TaskPlanLink":
			CheckBlockedGetProperty("TaskPlanLink", proxyContext);
			return publishedTask.TaskPlanLink;
		case "TaskType":
			CheckBlockedGetProperty("TaskType", proxyContext);
			return publishedTask.TaskType;
		case "UsePercentPhysicalWorkComplete":
			CheckBlockedGetProperty("UsePercentPhysicalWorkComplete", proxyContext);
			return publishedTask.UsePercentPhysicalWorkComplete;
		case "Work":
			CheckBlockedGetProperty("Work", proxyContext);
			return publishedTask.Work;
		case "WorkMilliseconds":
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			return publishedTask.WorkMilliseconds;
		case "WorkTimeSpan":
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			return publishedTask.WorkTimeSpan;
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
		//IL_1174: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!(target is PublishedTask publishedTask))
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
			DataConverter.WriteDouble(writer, publishedTask.ActualCost, proxyContext);
			break;
		case "ActualFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedTask.ActualFinish, proxyContext);
			break;
		case "ActualStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedTask.ActualStart, proxyContext);
			break;
		case "ActualWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedTask.ActualWork, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedTask.ActualWorkMilliseconds, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedTask.ActualWorkTimeSpan, proxyContext);
			break;
		case "Assignments":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Assignments", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedTask.Assignments, field.ObjectQuery, proxyContext);
			break;
		case "BudgetWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedTask.BudgetWork, proxyContext);
			break;
		case "BudgetWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedTask.BudgetWorkMilliseconds, proxyContext);
			break;
		case "BudgetWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedTask.BudgetWorkTimeSpan, proxyContext);
			break;
		case "Calendar":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Calendar", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedTask.Calendar, field.ObjectQuery, proxyContext);
			break;
		case "Completion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Completion", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedTask.Completion, proxyContext);
			break;
		case "ConstraintStartEnd":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ConstraintStartEnd", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedTask.ConstraintStartEnd, proxyContext);
			break;
		case "ConstraintType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ConstraintType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedTask.ConstraintType, proxyContext);
			break;
		case "Cost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Cost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedTask.Cost, proxyContext);
			break;
		case "Deadline":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Deadline", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedTask.Deadline, proxyContext);
			break;
		case "Duration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Duration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedTask.Duration, proxyContext);
			break;
		case "DurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedTask.DurationMilliseconds, proxyContext);
			break;
		case "DurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedTask.DurationTimeSpan, proxyContext);
			break;
		case "EntityLinks":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EntityLinks", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedTask.EntityLinks, field.ObjectQuery, proxyContext);
			break;
		case "Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Finish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedTask.Finish, proxyContext);
			break;
		case "FinishText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedTask.FinishText, proxyContext);
			break;
		case "FixedCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FixedCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedTask.FixedCost, proxyContext);
			break;
		case "IsActive":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsActive", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedTask.IsActive, proxyContext);
			break;
		case "IsEffortDriven":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsEffortDriven", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedTask.IsEffortDriven, proxyContext);
			break;
		case "IsLockedByManager":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedTask.IsLockedByManager, proxyContext);
			break;
		case "IsManual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsManual", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedTask.IsManual, proxyContext);
			break;
		case "IsMarked":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsMarked", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedTask.IsMarked, proxyContext);
			break;
		case "IsMilestone":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsMilestone", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedTask.IsMilestone, proxyContext);
			break;
		case "LevelingAdjustsAssignments":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LevelingAdjustsAssignments", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedTask.LevelingAdjustsAssignments, proxyContext);
			break;
		case "LevelingCanSplit":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LevelingCanSplit", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedTask.LevelingCanSplit, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedTask.Name, proxyContext);
			break;
		case "OutlineLevel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OutlineLevel", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedTask.OutlineLevel, proxyContext);
			break;
		case "Parent":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Parent", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedTask.Parent, field.ObjectQuery, proxyContext);
			break;
		case "PercentComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedTask.PercentComplete, proxyContext);
			break;
		case "PercentPhysicalWorkComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentPhysicalWorkComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedTask.PercentPhysicalWorkComplete, proxyContext);
			break;
		case "Predecessors":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Predecessors", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedTask.Predecessors, field.ObjectQuery, proxyContext);
			break;
		case "Priority":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Priority", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedTask.Priority, proxyContext);
			break;
		case "RemainingDuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingDuration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedTask.RemainingDuration, proxyContext);
			break;
		case "RemainingDurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingDurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedTask.RemainingDurationMilliseconds, proxyContext);
			break;
		case "RemainingDurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingDurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedTask.RemainingDurationTimeSpan, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedTask.Start, proxyContext);
			break;
		case "StartText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedTask.StartText, proxyContext);
			break;
		case "StatusManager":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StatusManager", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedTask.StatusManager, field.ObjectQuery, proxyContext);
			break;
		case "Successors":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Successors", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedTask.Successors, field.ObjectQuery, proxyContext);
			break;
		case "TaskPlanLink":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskPlanLink", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedTask.TaskPlanLink, field.ObjectQuery, proxyContext);
			break;
		case "TaskType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<TaskType>(writer, publishedTask.TaskType, proxyContext);
			break;
		case "UsePercentPhysicalWorkComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UsePercentPhysicalWorkComplete", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedTask.UsePercentPhysicalWorkComplete, proxyContext);
			break;
		case "Work":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Work", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedTask.Work, proxyContext);
			break;
		case "WorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedTask.WorkMilliseconds, proxyContext);
			break;
		case "WorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedTask.WorkTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_08d4: Unknown result type (might be due to invalid IL or missing references)
		if (target is PublishedTask publishedTask)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualCost", proxyContext);
			writer.WriteName("ActualCost");
			proxyContext.BeginPerformanceMarker("ActualCost");
			DataConverter.WriteDouble(writer, publishedTask.ActualCost, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCost");
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			writer.WriteName("ActualFinish");
			proxyContext.BeginPerformanceMarker("ActualFinish");
			DataConverter.WriteDateTime(writer, publishedTask.ActualFinish, proxyContext);
			proxyContext.EndPerformanceMarker("ActualFinish");
			CheckBlockedGetProperty("ActualStart", proxyContext);
			writer.WriteName("ActualStart");
			proxyContext.BeginPerformanceMarker("ActualStart");
			DataConverter.WriteDateTime(writer, publishedTask.ActualStart, proxyContext);
			proxyContext.EndPerformanceMarker("ActualStart");
			CheckBlockedGetProperty("ActualWork", proxyContext);
			writer.WriteName("ActualWork");
			proxyContext.BeginPerformanceMarker("ActualWork");
			DataConverter.WriteString(writer, publishedTask.ActualWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWork");
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			writer.WriteName("ActualWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualWorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedTask.ActualWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkMilliseconds");
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			writer.WriteName("ActualWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedTask.ActualWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkTimeSpan");
			CheckBlockedGetProperty("BudgetWork", proxyContext);
			writer.WriteName("BudgetWork");
			proxyContext.BeginPerformanceMarker("BudgetWork");
			DataConverter.WriteString(writer, publishedTask.BudgetWork, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetWork");
			CheckBlockedGetProperty("BudgetWorkMilliseconds", proxyContext);
			writer.WriteName("BudgetWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("BudgetWorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedTask.BudgetWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetWorkMilliseconds");
			CheckBlockedGetProperty("BudgetWorkTimeSpan", proxyContext);
			writer.WriteName("BudgetWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("BudgetWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedTask.BudgetWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetWorkTimeSpan");
			CheckBlockedGetProperty("Completion", proxyContext);
			writer.WriteName("Completion");
			proxyContext.BeginPerformanceMarker("Completion");
			DataConverter.WriteDateTime(writer, publishedTask.Completion, proxyContext);
			proxyContext.EndPerformanceMarker("Completion");
			CheckBlockedGetProperty("ConstraintStartEnd", proxyContext);
			writer.WriteName("ConstraintStartEnd");
			proxyContext.BeginPerformanceMarker("ConstraintStartEnd");
			DataConverter.WriteDateTime(writer, publishedTask.ConstraintStartEnd, proxyContext);
			proxyContext.EndPerformanceMarker("ConstraintStartEnd");
			CheckBlockedGetProperty("ConstraintType", proxyContext);
			writer.WriteName("ConstraintType");
			proxyContext.BeginPerformanceMarker("ConstraintType");
			DataConverter.WriteEnum(writer, publishedTask.ConstraintType, proxyContext);
			proxyContext.EndPerformanceMarker("ConstraintType");
			CheckBlockedGetProperty("Cost", proxyContext);
			writer.WriteName("Cost");
			proxyContext.BeginPerformanceMarker("Cost");
			DataConverter.WriteDouble(writer, publishedTask.Cost, proxyContext);
			proxyContext.EndPerformanceMarker("Cost");
			CheckBlockedGetProperty("Deadline", proxyContext);
			writer.WriteName("Deadline");
			proxyContext.BeginPerformanceMarker("Deadline");
			DataConverter.WriteDateTime(writer, publishedTask.Deadline, proxyContext);
			proxyContext.EndPerformanceMarker("Deadline");
			CheckBlockedGetProperty("Duration", proxyContext);
			writer.WriteName("Duration");
			proxyContext.BeginPerformanceMarker("Duration");
			DataConverter.WriteString(writer, publishedTask.Duration, proxyContext);
			proxyContext.EndPerformanceMarker("Duration");
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			writer.WriteName("DurationMilliseconds");
			proxyContext.BeginPerformanceMarker("DurationMilliseconds");
			DataConverter.WriteInt32(writer, publishedTask.DurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("DurationMilliseconds");
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			writer.WriteName("DurationTimeSpan");
			proxyContext.BeginPerformanceMarker("DurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedTask.DurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("DurationTimeSpan");
			CheckBlockedGetProperty("Finish", proxyContext);
			writer.WriteName("Finish");
			proxyContext.BeginPerformanceMarker("Finish");
			DataConverter.WriteDateTime(writer, publishedTask.Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Finish");
			CheckBlockedGetProperty("FinishText", proxyContext);
			writer.WriteName("FinishText");
			proxyContext.BeginPerformanceMarker("FinishText");
			DataConverter.WriteString(writer, publishedTask.FinishText, proxyContext);
			proxyContext.EndPerformanceMarker("FinishText");
			CheckBlockedGetProperty("FixedCost", proxyContext);
			writer.WriteName("FixedCost");
			proxyContext.BeginPerformanceMarker("FixedCost");
			DataConverter.WriteDouble(writer, publishedTask.FixedCost, proxyContext);
			proxyContext.EndPerformanceMarker("FixedCost");
			CheckBlockedGetProperty("IsActive", proxyContext);
			writer.WriteName("IsActive");
			proxyContext.BeginPerformanceMarker("IsActive");
			DataConverter.WriteBoolean(writer, publishedTask.IsActive, proxyContext);
			proxyContext.EndPerformanceMarker("IsActive");
			CheckBlockedGetProperty("IsEffortDriven", proxyContext);
			writer.WriteName("IsEffortDriven");
			proxyContext.BeginPerformanceMarker("IsEffortDriven");
			DataConverter.WriteBoolean(writer, publishedTask.IsEffortDriven, proxyContext);
			proxyContext.EndPerformanceMarker("IsEffortDriven");
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			writer.WriteName("IsLockedByManager");
			proxyContext.BeginPerformanceMarker("IsLockedByManager");
			DataConverter.WriteBoolean(writer, publishedTask.IsLockedByManager, proxyContext);
			proxyContext.EndPerformanceMarker("IsLockedByManager");
			CheckBlockedGetProperty("IsManual", proxyContext);
			writer.WriteName("IsManual");
			proxyContext.BeginPerformanceMarker("IsManual");
			DataConverter.WriteBoolean(writer, publishedTask.IsManual, proxyContext);
			proxyContext.EndPerformanceMarker("IsManual");
			CheckBlockedGetProperty("IsMarked", proxyContext);
			writer.WriteName("IsMarked");
			proxyContext.BeginPerformanceMarker("IsMarked");
			DataConverter.WriteBoolean(writer, publishedTask.IsMarked, proxyContext);
			proxyContext.EndPerformanceMarker("IsMarked");
			CheckBlockedGetProperty("IsMilestone", proxyContext);
			writer.WriteName("IsMilestone");
			proxyContext.BeginPerformanceMarker("IsMilestone");
			DataConverter.WriteBoolean(writer, publishedTask.IsMilestone, proxyContext);
			proxyContext.EndPerformanceMarker("IsMilestone");
			CheckBlockedGetProperty("LevelingAdjustsAssignments", proxyContext);
			writer.WriteName("LevelingAdjustsAssignments");
			proxyContext.BeginPerformanceMarker("LevelingAdjustsAssignments");
			DataConverter.WriteBoolean(writer, publishedTask.LevelingAdjustsAssignments, proxyContext);
			proxyContext.EndPerformanceMarker("LevelingAdjustsAssignments");
			CheckBlockedGetProperty("LevelingCanSplit", proxyContext);
			writer.WriteName("LevelingCanSplit");
			proxyContext.BeginPerformanceMarker("LevelingCanSplit");
			DataConverter.WriteBoolean(writer, publishedTask.LevelingCanSplit, proxyContext);
			proxyContext.EndPerformanceMarker("LevelingCanSplit");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, publishedTask.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("OutlineLevel", proxyContext);
			writer.WriteName("OutlineLevel");
			proxyContext.BeginPerformanceMarker("OutlineLevel");
			DataConverter.WriteInt32(writer, publishedTask.OutlineLevel, proxyContext);
			proxyContext.EndPerformanceMarker("OutlineLevel");
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			writer.WriteName("PercentComplete");
			proxyContext.BeginPerformanceMarker("PercentComplete");
			DataConverter.WriteInt32(writer, publishedTask.PercentComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentComplete");
			CheckBlockedGetProperty("PercentPhysicalWorkComplete", proxyContext);
			writer.WriteName("PercentPhysicalWorkComplete");
			proxyContext.BeginPerformanceMarker("PercentPhysicalWorkComplete");
			DataConverter.WriteInt32(writer, publishedTask.PercentPhysicalWorkComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentPhysicalWorkComplete");
			CheckBlockedGetProperty("Priority", proxyContext);
			writer.WriteName("Priority");
			proxyContext.BeginPerformanceMarker("Priority");
			DataConverter.WriteInt32(writer, publishedTask.Priority, proxyContext);
			proxyContext.EndPerformanceMarker("Priority");
			CheckBlockedGetProperty("RemainingDuration", proxyContext);
			writer.WriteName("RemainingDuration");
			proxyContext.BeginPerformanceMarker("RemainingDuration");
			DataConverter.WriteString(writer, publishedTask.RemainingDuration, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingDuration");
			CheckBlockedGetProperty("RemainingDurationMilliseconds", proxyContext);
			writer.WriteName("RemainingDurationMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingDurationMilliseconds");
			DataConverter.WriteInt32(writer, publishedTask.RemainingDurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingDurationMilliseconds");
			CheckBlockedGetProperty("RemainingDurationTimeSpan", proxyContext);
			writer.WriteName("RemainingDurationTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingDurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedTask.RemainingDurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingDurationTimeSpan");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, publishedTask.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
			CheckBlockedGetProperty("StartText", proxyContext);
			writer.WriteName("StartText");
			proxyContext.BeginPerformanceMarker("StartText");
			DataConverter.WriteString(writer, publishedTask.StartText, proxyContext);
			proxyContext.EndPerformanceMarker("StartText");
			CheckBlockedGetProperty("TaskType", proxyContext);
			writer.WriteName("TaskType");
			proxyContext.BeginPerformanceMarker("TaskType");
			DataConverter.WriteEnum<TaskType>(writer, publishedTask.TaskType, proxyContext);
			proxyContext.EndPerformanceMarker("TaskType");
			CheckBlockedGetProperty("UsePercentPhysicalWorkComplete", proxyContext);
			writer.WriteName("UsePercentPhysicalWorkComplete");
			proxyContext.BeginPerformanceMarker("UsePercentPhysicalWorkComplete");
			DataConverter.WriteBoolean(writer, publishedTask.UsePercentPhysicalWorkComplete, proxyContext);
			proxyContext.EndPerformanceMarker("UsePercentPhysicalWorkComplete");
			CheckBlockedGetProperty("Work", proxyContext);
			writer.WriteName("Work");
			proxyContext.BeginPerformanceMarker("Work");
			DataConverter.WriteString(writer, publishedTask.Work, proxyContext);
			proxyContext.EndPerformanceMarker("Work");
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			writer.WriteName("WorkMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedTask.WorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkMilliseconds");
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			writer.WriteName("WorkTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedTask.WorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("WorkTimeSpan");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is PublishedTask publishedTask))
		{
			return null;
		}
		return "2773cd35-dff7-43c7-bca4-fb00ae582fb4:" + publishedTask.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is PublishedTask publishedTask))
		{
			return null;
		}
		return publishedTask.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is PublishedTask publishedTask))
		{
			return null;
		}
		return publishedTask.ObjectVersion;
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
		if (!(target is PublishedTask publishedTask))
		{
			return null;
		}
		return publishedTask.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is PublishedTask publishedTask))
		{
			return null;
		}
		return publishedTask.GetCustomFieldValue(fieldName);
	}

	private static TaskPlanLink AddTaskPlanLink_MethodProxy(PublishedTask target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		TaskPlanLinksCreationInformation parameters = argument.ConvertTo<TaskPlanLinksCreationInformation>();
		return target.AddTaskPlanLink(parameters);
	}

	private static void DeleteTaskPlanLink_MethodProxy(PublishedTask target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteTaskPlanLink();
	}

	private static object GetFieldValue_MethodProxy(PublishedTask target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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
		if (!(target is PublishedTask target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "AddTaskPlanLink":
			isVoid = false;
			CheckBlockedMethod("AddTaskPlanLink", proxyContext);
			return AddTaskPlanLink_MethodProxy(target2, xmlargs, proxyContext);
		case "DeleteTaskPlanLink":
			isVoid = true;
			CheckBlockedMethod("DeleteTaskPlanLink", proxyContext);
			DeleteTaskPlanLink_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "GetFieldValue":
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(target2, xmlargs, proxyContext);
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
		MethodInformation item = new MethodInformation
		{
			Name = "AddTaskPlanLink",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful),
			OriginalName = "AddTaskPlanLink",
			WildcardPath = false,
			ReturnType = typeof(TaskPlanLink),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(TaskPlanLinksCreationInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "DeleteTaskPlanLink",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful),
			OriginalName = "DeleteTaskPlanLink",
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
			Name = "Assignments",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedAssignmentCollection),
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
			Name = "Calendar",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Calendar),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Calendar",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Completion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Completion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ConstraintStartEnd",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ConstraintStartEnd",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ConstraintType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ConstraintType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = ConstraintType.NotSpecified,
			OriginalName = "ConstraintType",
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
			Name = "Deadline",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Deadline",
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
			Name = "EntityLinks",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EntityLinksCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EntityLinks",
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
			Name = "FixedCost",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "FixedCost",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsActive",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsActive",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsEffortDriven",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsEffortDriven",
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
			Name = "IsManual",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsManual",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsMarked",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsMarked",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsMilestone",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsMilestone",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LevelingAdjustsAssignments",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "LevelingAdjustsAssignments",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LevelingCanSplit",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "LevelingCanSplit",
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
			Name = "OutlineLevel",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "OutlineLevel",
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
			PropertyType = typeof(PublishedTask),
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
			Name = "PercentPhysicalWorkComplete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "PercentPhysicalWorkComplete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Predecessors",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedTaskLinkCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Predecessors",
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
			Name = "RemainingDuration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RemainingDuration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingDurationMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RemainingDurationMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingDurationTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "RemainingDurationTimeSpan",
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
			Name = "StatusManager",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StatusManager",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Successors",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedTaskLinkCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Successors",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskPlanLink",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TaskPlanLink),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TaskPlanLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TaskType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(TaskType)0,
			OriginalName = "TaskType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UsePercentPhysicalWorkComplete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "UsePercentPhysicalWorkComplete",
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
