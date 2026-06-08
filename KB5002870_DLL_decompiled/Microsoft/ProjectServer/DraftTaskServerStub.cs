using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Scheduling;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(DraftTask), TargetTypeId = "{e2abe8fc-b8d6-4149-85a8-acb96ef6174b}")]
internal class DraftTaskServerStub : TaskServerStub
{
	private static string[] s_valueProperties = new string[45]
	{
		"ActualCost", "ActualFinish", "ActualStart", "ActualWork", "ActualWorkMilliseconds", "ActualWorkTimeSpan", "AddAfterId", "BudgetWork", "BudgetWorkMilliseconds", "BudgetWorkTimeSpan",
		"Completion", "ConstraintStartEnd", "ConstraintType", "Cost", "Deadline", "Duration", "DurationMilliseconds", "DurationTimeSpan", "Finish", "FinishText",
		"FixedCost", "IsActive", "IsEffortDriven", "IsLockedByManager", "IsManual", "IsMarked", "IsMilestone", "LevelingAdjustsAssignments", "LevelingCanSplit", "Name",
		"OutlineLevel", "ParentId", "PercentComplete", "PercentPhysicalWorkComplete", "Priority", "RemainingDuration", "RemainingDurationMilliseconds", "RemainingDurationTimeSpan", "Start", "StartText",
		"TaskType", "UsePercentPhysicalWorkComplete", "Work", "WorkMilliseconds", "WorkTimeSpan"
	};

	private static string[] s_refProperties = new string[6] { "Assignments", "Calendar", "Parent", "Predecessors", "StatusManager", "Successors" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[2] { "AddAfterId", "ParentId" };

	private static Guid s_targetTypeId = new Guid("{e2abe8fc-b8d6-4149-85a8-acb96ef6174b}");

	private static string[] s_checkVersionMethodNames = new string[1] { "UpdateCustomFields" };

	protected override Type TargetType => typeof(DraftTask);

	protected override Type TargetBaseType => typeof(Task);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.DraftTask";

	protected override bool HasExpandoFields => true;

	protected override string PutUpdateMethodName => "RESTfulUpdate";

	protected override string PatchUpdateMethodName => "RESTfulUpdate";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void SetCustomFieldValue_MethodProxy(DraftTask target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = DataConverter.ToObject(argument, proxyContext);
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void RESTfulUpdate_MethodProxy(DraftTask target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	private static QueueJob UpdateCustomFields_MethodProxy(DraftTask target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Dictionary<string, object> customFieldDictionary = DataConverter.ToDictionary<object>(argument, proxyContext);
		return target.UpdateCustomFields(customFieldDictionary);
	}

	private static void DeleteObject_MethodProxy(DraftTask target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static object GetFieldValue_MethodProxy(DraftTask target, XmlNodeList xmlargs, ProxyContext proxyContext)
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
		if (!(target is DraftTask target2))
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
		case "UpdateCustomFields":
			isVoid = false;
			CheckBlockedMethod("UpdateCustomFields", proxyContext);
			return UpdateCustomFields_MethodProxy(target2, xmlargs, proxyContext);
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
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftTask draftTask))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualCost":
			CheckBlockedGetProperty("ActualCost", proxyContext);
			return draftTask.ActualCost;
		case "ActualFinish":
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			return draftTask.ActualFinish;
		case "ActualStart":
			CheckBlockedGetProperty("ActualStart", proxyContext);
			return draftTask.ActualStart;
		case "ActualWork":
			CheckBlockedGetProperty("ActualWork", proxyContext);
			return draftTask.ActualWork;
		case "ActualWorkMilliseconds":
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			return draftTask.ActualWorkMilliseconds;
		case "ActualWorkTimeSpan":
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			return draftTask.ActualWorkTimeSpan;
		case "AddAfterId":
			CheckBlockedGetProperty("AddAfterId", proxyContext);
			return draftTask.AddAfterId;
		case "Assignments":
			CheckBlockedGetProperty("Assignments", proxyContext);
			return draftTask.Assignments;
		case "BudgetWork":
			CheckBlockedGetProperty("BudgetWork", proxyContext);
			return draftTask.BudgetWork;
		case "BudgetWorkMilliseconds":
			CheckBlockedGetProperty("BudgetWorkMilliseconds", proxyContext);
			return draftTask.BudgetWorkMilliseconds;
		case "BudgetWorkTimeSpan":
			CheckBlockedGetProperty("BudgetWorkTimeSpan", proxyContext);
			return draftTask.BudgetWorkTimeSpan;
		case "Calendar":
			CheckBlockedGetProperty("Calendar", proxyContext);
			return draftTask.Calendar;
		case "Completion":
			CheckBlockedGetProperty("Completion", proxyContext);
			return draftTask.Completion;
		case "ConstraintStartEnd":
			CheckBlockedGetProperty("ConstraintStartEnd", proxyContext);
			return draftTask.ConstraintStartEnd;
		case "ConstraintType":
			CheckBlockedGetProperty("ConstraintType", proxyContext);
			return draftTask.ConstraintType;
		case "Cost":
			CheckBlockedGetProperty("Cost", proxyContext);
			return draftTask.Cost;
		case "Deadline":
			CheckBlockedGetProperty("Deadline", proxyContext);
			return draftTask.Deadline;
		case "Duration":
			CheckBlockedGetProperty("Duration", proxyContext);
			return draftTask.Duration;
		case "DurationMilliseconds":
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			return draftTask.DurationMilliseconds;
		case "DurationTimeSpan":
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			return draftTask.DurationTimeSpan;
		case "Finish":
			CheckBlockedGetProperty("Finish", proxyContext);
			return draftTask.Finish;
		case "FinishText":
			CheckBlockedGetProperty("FinishText", proxyContext);
			return draftTask.FinishText;
		case "FixedCost":
			CheckBlockedGetProperty("FixedCost", proxyContext);
			return draftTask.FixedCost;
		case "IsActive":
			CheckBlockedGetProperty("IsActive", proxyContext);
			return draftTask.IsActive;
		case "IsEffortDriven":
			CheckBlockedGetProperty("IsEffortDriven", proxyContext);
			return draftTask.IsEffortDriven;
		case "IsLockedByManager":
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			return draftTask.IsLockedByManager;
		case "IsManual":
			CheckBlockedGetProperty("IsManual", proxyContext);
			return draftTask.IsManual;
		case "IsMarked":
			CheckBlockedGetProperty("IsMarked", proxyContext);
			return draftTask.IsMarked;
		case "IsMilestone":
			CheckBlockedGetProperty("IsMilestone", proxyContext);
			return draftTask.IsMilestone;
		case "LevelingAdjustsAssignments":
			CheckBlockedGetProperty("LevelingAdjustsAssignments", proxyContext);
			return draftTask.LevelingAdjustsAssignments;
		case "LevelingCanSplit":
			CheckBlockedGetProperty("LevelingCanSplit", proxyContext);
			return draftTask.LevelingCanSplit;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return draftTask.Name;
		case "OutlineLevel":
			CheckBlockedGetProperty("OutlineLevel", proxyContext);
			return draftTask.OutlineLevel;
		case "Parent":
			CheckBlockedGetProperty("Parent", proxyContext);
			return draftTask.Parent;
		case "ParentId":
			CheckBlockedGetProperty("ParentId", proxyContext);
			return draftTask.ParentId;
		case "PercentComplete":
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			return draftTask.PercentComplete;
		case "PercentPhysicalWorkComplete":
			CheckBlockedGetProperty("PercentPhysicalWorkComplete", proxyContext);
			return draftTask.PercentPhysicalWorkComplete;
		case "Predecessors":
			CheckBlockedGetProperty("Predecessors", proxyContext);
			return draftTask.Predecessors;
		case "Priority":
			CheckBlockedGetProperty("Priority", proxyContext);
			return draftTask.Priority;
		case "RemainingDuration":
			CheckBlockedGetProperty("RemainingDuration", proxyContext);
			return draftTask.RemainingDuration;
		case "RemainingDurationMilliseconds":
			CheckBlockedGetProperty("RemainingDurationMilliseconds", proxyContext);
			return draftTask.RemainingDurationMilliseconds;
		case "RemainingDurationTimeSpan":
			CheckBlockedGetProperty("RemainingDurationTimeSpan", proxyContext);
			return draftTask.RemainingDurationTimeSpan;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return draftTask.Start;
		case "StartText":
			CheckBlockedGetProperty("StartText", proxyContext);
			return draftTask.StartText;
		case "StatusManager":
			CheckBlockedGetProperty("StatusManager", proxyContext);
			return draftTask.StatusManager;
		case "Successors":
			CheckBlockedGetProperty("Successors", proxyContext);
			return draftTask.Successors;
		case "TaskType":
			CheckBlockedGetProperty("TaskType", proxyContext);
			return draftTask.TaskType;
		case "UsePercentPhysicalWorkComplete":
			CheckBlockedGetProperty("UsePercentPhysicalWorkComplete", proxyContext);
			return draftTask.UsePercentPhysicalWorkComplete;
		case "Work":
			CheckBlockedGetProperty("Work", proxyContext);
			return draftTask.Work;
		case "WorkMilliseconds":
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			return draftTask.WorkMilliseconds;
		case "WorkTimeSpan":
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			return draftTask.WorkTimeSpan;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftTask draftTask))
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
			draftTask.ActualCost = DataConverter.ToDouble(node, proxyContext);
			break;
		case "ActualFinish":
			CheckBlockedSetProperty("ActualFinish", proxyContext);
			draftTask.ActualFinish = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ActualStart":
			CheckBlockedSetProperty("ActualStart", proxyContext);
			draftTask.ActualStart = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ActualWork":
			CheckBlockedSetProperty("ActualWork", proxyContext);
			draftTask.ActualWork = DataConverter.ToString(node, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			CheckBlockedSetProperty("ActualWorkMilliseconds", proxyContext);
			draftTask.ActualWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			CheckBlockedSetProperty("ActualWorkTimeSpan", proxyContext);
			draftTask.ActualWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "BudgetWork":
			CheckBlockedSetProperty("BudgetWork", proxyContext);
			draftTask.BudgetWork = DataConverter.ToString(node, proxyContext);
			break;
		case "BudgetWorkMilliseconds":
			CheckBlockedSetProperty("BudgetWorkMilliseconds", proxyContext);
			draftTask.BudgetWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "BudgetWorkTimeSpan":
			CheckBlockedSetProperty("BudgetWorkTimeSpan", proxyContext);
			draftTask.BudgetWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Calendar":
			CheckBlockedSetProperty("Calendar", proxyContext);
			draftTask.Calendar = DataConverter.GetObject<Calendar>(node, proxyContext);
			break;
		case "Completion":
			CheckBlockedSetProperty("Completion", proxyContext);
			draftTask.Completion = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ConstraintStartEnd":
			CheckBlockedSetProperty("ConstraintStartEnd", proxyContext);
			draftTask.ConstraintStartEnd = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ConstraintType":
			CheckBlockedSetProperty("ConstraintType", proxyContext);
			draftTask.ConstraintType = DataConverter.ToEnum<ConstraintType>(node, proxyContext);
			break;
		case "Cost":
			CheckBlockedSetProperty("Cost", proxyContext);
			draftTask.Cost = DataConverter.ToDouble(node, proxyContext);
			break;
		case "Deadline":
			CheckBlockedSetProperty("Deadline", proxyContext);
			draftTask.Deadline = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "Duration":
			CheckBlockedSetProperty("Duration", proxyContext);
			draftTask.Duration = DataConverter.ToString(node, proxyContext);
			break;
		case "DurationMilliseconds":
			CheckBlockedSetProperty("DurationMilliseconds", proxyContext);
			draftTask.DurationMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "DurationTimeSpan":
			CheckBlockedSetProperty("DurationTimeSpan", proxyContext);
			draftTask.DurationTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Finish":
			CheckBlockedSetProperty("Finish", proxyContext);
			draftTask.Finish = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "FinishText":
			CheckBlockedSetProperty("FinishText", proxyContext);
			draftTask.FinishText = DataConverter.ToString(node, proxyContext);
			break;
		case "FixedCost":
			CheckBlockedSetProperty("FixedCost", proxyContext);
			draftTask.FixedCost = DataConverter.ToDouble(node, proxyContext);
			break;
		case "IsActive":
			CheckBlockedSetProperty("IsActive", proxyContext);
			draftTask.IsActive = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsEffortDriven":
			CheckBlockedSetProperty("IsEffortDriven", proxyContext);
			draftTask.IsEffortDriven = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsLockedByManager":
			CheckBlockedSetProperty("IsLockedByManager", proxyContext);
			draftTask.IsLockedByManager = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsManual":
			CheckBlockedSetProperty("IsManual", proxyContext);
			draftTask.IsManual = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsMarked":
			CheckBlockedSetProperty("IsMarked", proxyContext);
			draftTask.IsMarked = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsMilestone":
			CheckBlockedSetProperty("IsMilestone", proxyContext);
			draftTask.IsMilestone = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "LevelingAdjustsAssignments":
			CheckBlockedSetProperty("LevelingAdjustsAssignments", proxyContext);
			draftTask.LevelingAdjustsAssignments = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "LevelingCanSplit":
			CheckBlockedSetProperty("LevelingCanSplit", proxyContext);
			draftTask.LevelingCanSplit = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			draftTask.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "OutlineLevel":
			CheckBlockedSetProperty("OutlineLevel", proxyContext);
			draftTask.OutlineLevel = DataConverter.ToInt32(node, proxyContext);
			break;
		case "PercentComplete":
			CheckBlockedSetProperty("PercentComplete", proxyContext);
			draftTask.PercentComplete = DataConverter.ToInt32(node, proxyContext);
			break;
		case "PercentPhysicalWorkComplete":
			CheckBlockedSetProperty("PercentPhysicalWorkComplete", proxyContext);
			draftTask.PercentPhysicalWorkComplete = DataConverter.ToInt32(node, proxyContext);
			break;
		case "Priority":
			CheckBlockedSetProperty("Priority", proxyContext);
			draftTask.Priority = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RemainingDuration":
			CheckBlockedSetProperty("RemainingDuration", proxyContext);
			draftTask.RemainingDuration = DataConverter.ToString(node, proxyContext);
			break;
		case "RemainingDurationMilliseconds":
			CheckBlockedSetProperty("RemainingDurationMilliseconds", proxyContext);
			draftTask.RemainingDurationMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RemainingDurationTimeSpan":
			CheckBlockedSetProperty("RemainingDurationTimeSpan", proxyContext);
			draftTask.RemainingDurationTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Start":
			CheckBlockedSetProperty("Start", proxyContext);
			draftTask.Start = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "StartText":
			CheckBlockedSetProperty("StartText", proxyContext);
			draftTask.StartText = DataConverter.ToString(node, proxyContext);
			break;
		case "StatusManager":
			CheckBlockedSetProperty("StatusManager", proxyContext);
			draftTask.StatusManager = DataConverter.GetObject<SPUser>(node, proxyContext);
			break;
		case "TaskType":
			CheckBlockedSetProperty("TaskType", proxyContext);
			draftTask.TaskType = DataConverter.ToEnum<TaskType>(node, proxyContext);
			break;
		case "UsePercentPhysicalWorkComplete":
			CheckBlockedSetProperty("UsePercentPhysicalWorkComplete", proxyContext);
			draftTask.UsePercentPhysicalWorkComplete = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Work":
			CheckBlockedSetProperty("Work", proxyContext);
			draftTask.Work = DataConverter.ToString(node, proxyContext);
			break;
		case "WorkMilliseconds":
			CheckBlockedSetProperty("WorkMilliseconds", proxyContext);
			draftTask.WorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "WorkTimeSpan":
			CheckBlockedSetProperty("WorkTimeSpan", proxyContext);
			draftTask.WorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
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
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!(target is DraftTask draftTask))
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
			DataConverter.WriteDouble(writer, draftTask.ActualCost, proxyContext);
			break;
		case "ActualFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftTask.ActualFinish, proxyContext);
			break;
		case "ActualStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftTask.ActualStart, proxyContext);
			break;
		case "ActualWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftTask.ActualWork, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftTask.ActualWorkMilliseconds, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftTask.ActualWorkTimeSpan, proxyContext);
			break;
		case "AddAfterId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AddAfterId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, draftTask.AddAfterId, proxyContext);
			break;
		case "Assignments":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Assignments", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftTask.Assignments, field.ObjectQuery, proxyContext);
			break;
		case "BudgetWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftTask.BudgetWork, proxyContext);
			break;
		case "BudgetWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftTask.BudgetWorkMilliseconds, proxyContext);
			break;
		case "BudgetWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftTask.BudgetWorkTimeSpan, proxyContext);
			break;
		case "Calendar":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Calendar", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftTask.Calendar, field.ObjectQuery, proxyContext);
			break;
		case "Completion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Completion", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftTask.Completion, proxyContext);
			break;
		case "ConstraintStartEnd":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ConstraintStartEnd", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftTask.ConstraintStartEnd, proxyContext);
			break;
		case "ConstraintType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ConstraintType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftTask.ConstraintType, proxyContext);
			break;
		case "Cost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Cost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftTask.Cost, proxyContext);
			break;
		case "Deadline":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Deadline", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftTask.Deadline, proxyContext);
			break;
		case "Duration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Duration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftTask.Duration, proxyContext);
			break;
		case "DurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftTask.DurationMilliseconds, proxyContext);
			break;
		case "DurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftTask.DurationTimeSpan, proxyContext);
			break;
		case "Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Finish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftTask.Finish, proxyContext);
			break;
		case "FinishText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftTask.FinishText, proxyContext);
			break;
		case "FixedCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FixedCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftTask.FixedCost, proxyContext);
			break;
		case "IsActive":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsActive", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftTask.IsActive, proxyContext);
			break;
		case "IsEffortDriven":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsEffortDriven", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftTask.IsEffortDriven, proxyContext);
			break;
		case "IsLockedByManager":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftTask.IsLockedByManager, proxyContext);
			break;
		case "IsManual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsManual", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftTask.IsManual, proxyContext);
			break;
		case "IsMarked":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsMarked", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftTask.IsMarked, proxyContext);
			break;
		case "IsMilestone":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsMilestone", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftTask.IsMilestone, proxyContext);
			break;
		case "LevelingAdjustsAssignments":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LevelingAdjustsAssignments", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftTask.LevelingAdjustsAssignments, proxyContext);
			break;
		case "LevelingCanSplit":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LevelingCanSplit", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftTask.LevelingCanSplit, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftTask.Name, proxyContext);
			break;
		case "OutlineLevel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OutlineLevel", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftTask.OutlineLevel, proxyContext);
			break;
		case "Parent":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Parent", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftTask.Parent, field.ObjectQuery, proxyContext);
			break;
		case "ParentId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ParentId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, draftTask.ParentId, proxyContext);
			break;
		case "PercentComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftTask.PercentComplete, proxyContext);
			break;
		case "PercentPhysicalWorkComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentPhysicalWorkComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftTask.PercentPhysicalWorkComplete, proxyContext);
			break;
		case "Predecessors":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Predecessors", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftTask.Predecessors, field.ObjectQuery, proxyContext);
			break;
		case "Priority":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Priority", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftTask.Priority, proxyContext);
			break;
		case "RemainingDuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingDuration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftTask.RemainingDuration, proxyContext);
			break;
		case "RemainingDurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingDurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftTask.RemainingDurationMilliseconds, proxyContext);
			break;
		case "RemainingDurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingDurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftTask.RemainingDurationTimeSpan, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftTask.Start, proxyContext);
			break;
		case "StartText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftTask.StartText, proxyContext);
			break;
		case "StatusManager":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StatusManager", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftTask.StatusManager, field.ObjectQuery, proxyContext);
			break;
		case "Successors":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Successors", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftTask.Successors, field.ObjectQuery, proxyContext);
			break;
		case "TaskType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<TaskType>(writer, draftTask.TaskType, proxyContext);
			break;
		case "UsePercentPhysicalWorkComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UsePercentPhysicalWorkComplete", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftTask.UsePercentPhysicalWorkComplete, proxyContext);
			break;
		case "Work":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Work", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftTask.Work, proxyContext);
			break;
		case "WorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftTask.WorkMilliseconds, proxyContext);
			break;
		case "WorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftTask.WorkTimeSpan, proxyContext);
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
		if (target is DraftTask draftTask)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualCost", proxyContext);
			writer.WriteName("ActualCost");
			proxyContext.BeginPerformanceMarker("ActualCost");
			DataConverter.WriteDouble(writer, draftTask.ActualCost, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCost");
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			writer.WriteName("ActualFinish");
			proxyContext.BeginPerformanceMarker("ActualFinish");
			DataConverter.WriteDateTime(writer, draftTask.ActualFinish, proxyContext);
			proxyContext.EndPerformanceMarker("ActualFinish");
			CheckBlockedGetProperty("ActualStart", proxyContext);
			writer.WriteName("ActualStart");
			proxyContext.BeginPerformanceMarker("ActualStart");
			DataConverter.WriteDateTime(writer, draftTask.ActualStart, proxyContext);
			proxyContext.EndPerformanceMarker("ActualStart");
			CheckBlockedGetProperty("ActualWork", proxyContext);
			writer.WriteName("ActualWork");
			proxyContext.BeginPerformanceMarker("ActualWork");
			DataConverter.WriteString(writer, draftTask.ActualWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWork");
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			writer.WriteName("ActualWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualWorkMilliseconds");
			DataConverter.WriteInt32(writer, draftTask.ActualWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkMilliseconds");
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			writer.WriteName("ActualWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftTask.ActualWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkTimeSpan");
			CheckBlockedGetProperty("BudgetWork", proxyContext);
			writer.WriteName("BudgetWork");
			proxyContext.BeginPerformanceMarker("BudgetWork");
			DataConverter.WriteString(writer, draftTask.BudgetWork, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetWork");
			CheckBlockedGetProperty("BudgetWorkMilliseconds", proxyContext);
			writer.WriteName("BudgetWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("BudgetWorkMilliseconds");
			DataConverter.WriteInt32(writer, draftTask.BudgetWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetWorkMilliseconds");
			CheckBlockedGetProperty("BudgetWorkTimeSpan", proxyContext);
			writer.WriteName("BudgetWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("BudgetWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftTask.BudgetWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetWorkTimeSpan");
			CheckBlockedGetProperty("Completion", proxyContext);
			writer.WriteName("Completion");
			proxyContext.BeginPerformanceMarker("Completion");
			DataConverter.WriteDateTime(writer, draftTask.Completion, proxyContext);
			proxyContext.EndPerformanceMarker("Completion");
			CheckBlockedGetProperty("ConstraintStartEnd", proxyContext);
			writer.WriteName("ConstraintStartEnd");
			proxyContext.BeginPerformanceMarker("ConstraintStartEnd");
			DataConverter.WriteDateTime(writer, draftTask.ConstraintStartEnd, proxyContext);
			proxyContext.EndPerformanceMarker("ConstraintStartEnd");
			CheckBlockedGetProperty("ConstraintType", proxyContext);
			writer.WriteName("ConstraintType");
			proxyContext.BeginPerformanceMarker("ConstraintType");
			DataConverter.WriteEnum(writer, draftTask.ConstraintType, proxyContext);
			proxyContext.EndPerformanceMarker("ConstraintType");
			CheckBlockedGetProperty("Cost", proxyContext);
			writer.WriteName("Cost");
			proxyContext.BeginPerformanceMarker("Cost");
			DataConverter.WriteDouble(writer, draftTask.Cost, proxyContext);
			proxyContext.EndPerformanceMarker("Cost");
			CheckBlockedGetProperty("Deadline", proxyContext);
			writer.WriteName("Deadline");
			proxyContext.BeginPerformanceMarker("Deadline");
			DataConverter.WriteDateTime(writer, draftTask.Deadline, proxyContext);
			proxyContext.EndPerformanceMarker("Deadline");
			CheckBlockedGetProperty("Duration", proxyContext);
			writer.WriteName("Duration");
			proxyContext.BeginPerformanceMarker("Duration");
			DataConverter.WriteString(writer, draftTask.Duration, proxyContext);
			proxyContext.EndPerformanceMarker("Duration");
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			writer.WriteName("DurationMilliseconds");
			proxyContext.BeginPerformanceMarker("DurationMilliseconds");
			DataConverter.WriteInt32(writer, draftTask.DurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("DurationMilliseconds");
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			writer.WriteName("DurationTimeSpan");
			proxyContext.BeginPerformanceMarker("DurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftTask.DurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("DurationTimeSpan");
			CheckBlockedGetProperty("Finish", proxyContext);
			writer.WriteName("Finish");
			proxyContext.BeginPerformanceMarker("Finish");
			DataConverter.WriteDateTime(writer, draftTask.Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Finish");
			CheckBlockedGetProperty("FinishText", proxyContext);
			writer.WriteName("FinishText");
			proxyContext.BeginPerformanceMarker("FinishText");
			DataConverter.WriteString(writer, draftTask.FinishText, proxyContext);
			proxyContext.EndPerformanceMarker("FinishText");
			CheckBlockedGetProperty("FixedCost", proxyContext);
			writer.WriteName("FixedCost");
			proxyContext.BeginPerformanceMarker("FixedCost");
			DataConverter.WriteDouble(writer, draftTask.FixedCost, proxyContext);
			proxyContext.EndPerformanceMarker("FixedCost");
			CheckBlockedGetProperty("IsActive", proxyContext);
			writer.WriteName("IsActive");
			proxyContext.BeginPerformanceMarker("IsActive");
			DataConverter.WriteBoolean(writer, draftTask.IsActive, proxyContext);
			proxyContext.EndPerformanceMarker("IsActive");
			CheckBlockedGetProperty("IsEffortDriven", proxyContext);
			writer.WriteName("IsEffortDriven");
			proxyContext.BeginPerformanceMarker("IsEffortDriven");
			DataConverter.WriteBoolean(writer, draftTask.IsEffortDriven, proxyContext);
			proxyContext.EndPerformanceMarker("IsEffortDriven");
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			writer.WriteName("IsLockedByManager");
			proxyContext.BeginPerformanceMarker("IsLockedByManager");
			DataConverter.WriteBoolean(writer, draftTask.IsLockedByManager, proxyContext);
			proxyContext.EndPerformanceMarker("IsLockedByManager");
			CheckBlockedGetProperty("IsManual", proxyContext);
			writer.WriteName("IsManual");
			proxyContext.BeginPerformanceMarker("IsManual");
			DataConverter.WriteBoolean(writer, draftTask.IsManual, proxyContext);
			proxyContext.EndPerformanceMarker("IsManual");
			CheckBlockedGetProperty("IsMarked", proxyContext);
			writer.WriteName("IsMarked");
			proxyContext.BeginPerformanceMarker("IsMarked");
			DataConverter.WriteBoolean(writer, draftTask.IsMarked, proxyContext);
			proxyContext.EndPerformanceMarker("IsMarked");
			CheckBlockedGetProperty("IsMilestone", proxyContext);
			writer.WriteName("IsMilestone");
			proxyContext.BeginPerformanceMarker("IsMilestone");
			DataConverter.WriteBoolean(writer, draftTask.IsMilestone, proxyContext);
			proxyContext.EndPerformanceMarker("IsMilestone");
			CheckBlockedGetProperty("LevelingAdjustsAssignments", proxyContext);
			writer.WriteName("LevelingAdjustsAssignments");
			proxyContext.BeginPerformanceMarker("LevelingAdjustsAssignments");
			DataConverter.WriteBoolean(writer, draftTask.LevelingAdjustsAssignments, proxyContext);
			proxyContext.EndPerformanceMarker("LevelingAdjustsAssignments");
			CheckBlockedGetProperty("LevelingCanSplit", proxyContext);
			writer.WriteName("LevelingCanSplit");
			proxyContext.BeginPerformanceMarker("LevelingCanSplit");
			DataConverter.WriteBoolean(writer, draftTask.LevelingCanSplit, proxyContext);
			proxyContext.EndPerformanceMarker("LevelingCanSplit");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, draftTask.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("OutlineLevel", proxyContext);
			writer.WriteName("OutlineLevel");
			proxyContext.BeginPerformanceMarker("OutlineLevel");
			DataConverter.WriteInt32(writer, draftTask.OutlineLevel, proxyContext);
			proxyContext.EndPerformanceMarker("OutlineLevel");
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			writer.WriteName("PercentComplete");
			proxyContext.BeginPerformanceMarker("PercentComplete");
			DataConverter.WriteInt32(writer, draftTask.PercentComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentComplete");
			CheckBlockedGetProperty("PercentPhysicalWorkComplete", proxyContext);
			writer.WriteName("PercentPhysicalWorkComplete");
			proxyContext.BeginPerformanceMarker("PercentPhysicalWorkComplete");
			DataConverter.WriteInt32(writer, draftTask.PercentPhysicalWorkComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentPhysicalWorkComplete");
			CheckBlockedGetProperty("Priority", proxyContext);
			writer.WriteName("Priority");
			proxyContext.BeginPerformanceMarker("Priority");
			DataConverter.WriteInt32(writer, draftTask.Priority, proxyContext);
			proxyContext.EndPerformanceMarker("Priority");
			CheckBlockedGetProperty("RemainingDuration", proxyContext);
			writer.WriteName("RemainingDuration");
			proxyContext.BeginPerformanceMarker("RemainingDuration");
			DataConverter.WriteString(writer, draftTask.RemainingDuration, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingDuration");
			CheckBlockedGetProperty("RemainingDurationMilliseconds", proxyContext);
			writer.WriteName("RemainingDurationMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingDurationMilliseconds");
			DataConverter.WriteInt32(writer, draftTask.RemainingDurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingDurationMilliseconds");
			CheckBlockedGetProperty("RemainingDurationTimeSpan", proxyContext);
			writer.WriteName("RemainingDurationTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingDurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftTask.RemainingDurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingDurationTimeSpan");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, draftTask.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
			CheckBlockedGetProperty("StartText", proxyContext);
			writer.WriteName("StartText");
			proxyContext.BeginPerformanceMarker("StartText");
			DataConverter.WriteString(writer, draftTask.StartText, proxyContext);
			proxyContext.EndPerformanceMarker("StartText");
			CheckBlockedGetProperty("TaskType", proxyContext);
			writer.WriteName("TaskType");
			proxyContext.BeginPerformanceMarker("TaskType");
			DataConverter.WriteEnum<TaskType>(writer, draftTask.TaskType, proxyContext);
			proxyContext.EndPerformanceMarker("TaskType");
			CheckBlockedGetProperty("UsePercentPhysicalWorkComplete", proxyContext);
			writer.WriteName("UsePercentPhysicalWorkComplete");
			proxyContext.BeginPerformanceMarker("UsePercentPhysicalWorkComplete");
			DataConverter.WriteBoolean(writer, draftTask.UsePercentPhysicalWorkComplete, proxyContext);
			proxyContext.EndPerformanceMarker("UsePercentPhysicalWorkComplete");
			CheckBlockedGetProperty("Work", proxyContext);
			writer.WriteName("Work");
			proxyContext.BeginPerformanceMarker("Work");
			DataConverter.WriteString(writer, draftTask.Work, proxyContext);
			proxyContext.EndPerformanceMarker("Work");
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			writer.WriteName("WorkMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkMilliseconds");
			DataConverter.WriteInt32(writer, draftTask.WorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkMilliseconds");
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			writer.WriteName("WorkTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftTask.WorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("WorkTimeSpan");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is DraftTask draftTask))
		{
			return null;
		}
		return "09bf471d-8518-43b1-a153-3fec40da1f05:" + draftTask.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is DraftTask draftTask))
		{
			return null;
		}
		return draftTask.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is DraftTask draftTask))
		{
			return null;
		}
		return draftTask.ObjectVersion;
	}

	protected override bool ShouldCheckObjectVersionForMethod(string methodName)
	{
		if (Array.IndexOf(s_checkVersionMethodNames, methodName) >= 0)
		{
			return true;
		}
		return base.ShouldCheckObjectVersionForMethod(methodName);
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
		if (!(target is DraftTask draftTask))
		{
			return null;
		}
		return draftTask.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is DraftTask draftTask))
		{
			return null;
		}
		return draftTask.GetCustomFieldValue(fieldName);
	}

	private static void SetCustomFieldValue_MethodProxy(DraftTask target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = argument.ConvertTo<object>();
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void RESTfulUpdate_MethodProxy(DraftTask target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	private static QueueJob UpdateCustomFields_MethodProxy(DraftTask target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Dictionary<string, object> customFieldDictionary = argument.ConvertTo<Dictionary<string, object>>();
		return target.UpdateCustomFields(customFieldDictionary);
	}

	private static void DeleteObject_MethodProxy(DraftTask target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static object GetFieldValue_MethodProxy(DraftTask target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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
		if (!(target is DraftTask target2))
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
		case "UpdateCustomFields":
			isVoid = false;
			CheckBlockedMethod("UpdateCustomFields", proxyContext);
			return UpdateCustomFields_MethodProxy(target2, xmlargs, proxyContext);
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
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftTask draftTask))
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
			draftTask.ActualCost = node.ConvertTo<double>();
			break;
		case "ActualFinish":
			CheckBlockedSetProperty("ActualFinish", proxyContext);
			draftTask.ActualFinish = node.ConvertTo<DateTime>();
			break;
		case "ActualStart":
			CheckBlockedSetProperty("ActualStart", proxyContext);
			draftTask.ActualStart = node.ConvertTo<DateTime>();
			break;
		case "ActualWork":
			CheckBlockedSetProperty("ActualWork", proxyContext);
			draftTask.ActualWork = node.ConvertTo<string>();
			break;
		case "ActualWorkMilliseconds":
			CheckBlockedSetProperty("ActualWorkMilliseconds", proxyContext);
			draftTask.ActualWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "ActualWorkTimeSpan":
			CheckBlockedSetProperty("ActualWorkTimeSpan", proxyContext);
			draftTask.ActualWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "BudgetWork":
			CheckBlockedSetProperty("BudgetWork", proxyContext);
			draftTask.BudgetWork = node.ConvertTo<string>();
			break;
		case "BudgetWorkMilliseconds":
			CheckBlockedSetProperty("BudgetWorkMilliseconds", proxyContext);
			draftTask.BudgetWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "BudgetWorkTimeSpan":
			CheckBlockedSetProperty("BudgetWorkTimeSpan", proxyContext);
			draftTask.BudgetWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Calendar":
			CheckBlockedSetProperty("Calendar", proxyContext);
			draftTask.Calendar = node.ConvertTo<Calendar>();
			break;
		case "Completion":
			CheckBlockedSetProperty("Completion", proxyContext);
			draftTask.Completion = node.ConvertTo<DateTime>();
			break;
		case "ConstraintStartEnd":
			CheckBlockedSetProperty("ConstraintStartEnd", proxyContext);
			draftTask.ConstraintStartEnd = node.ConvertTo<DateTime>();
			break;
		case "ConstraintType":
			CheckBlockedSetProperty("ConstraintType", proxyContext);
			draftTask.ConstraintType = node.ConvertTo<ConstraintType>();
			break;
		case "Cost":
			CheckBlockedSetProperty("Cost", proxyContext);
			draftTask.Cost = node.ConvertTo<double>();
			break;
		case "Deadline":
			CheckBlockedSetProperty("Deadline", proxyContext);
			draftTask.Deadline = node.ConvertTo<DateTime>();
			break;
		case "Duration":
			CheckBlockedSetProperty("Duration", proxyContext);
			draftTask.Duration = node.ConvertTo<string>();
			break;
		case "DurationMilliseconds":
			CheckBlockedSetProperty("DurationMilliseconds", proxyContext);
			draftTask.DurationMilliseconds = node.ConvertTo<int>();
			break;
		case "DurationTimeSpan":
			CheckBlockedSetProperty("DurationTimeSpan", proxyContext);
			draftTask.DurationTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Finish":
			CheckBlockedSetProperty("Finish", proxyContext);
			draftTask.Finish = node.ConvertTo<DateTime>();
			break;
		case "FinishText":
			CheckBlockedSetProperty("FinishText", proxyContext);
			draftTask.FinishText = node.ConvertTo<string>();
			break;
		case "FixedCost":
			CheckBlockedSetProperty("FixedCost", proxyContext);
			draftTask.FixedCost = node.ConvertTo<double>();
			break;
		case "IsActive":
			CheckBlockedSetProperty("IsActive", proxyContext);
			draftTask.IsActive = node.ConvertTo<bool>();
			break;
		case "IsEffortDriven":
			CheckBlockedSetProperty("IsEffortDriven", proxyContext);
			draftTask.IsEffortDriven = node.ConvertTo<bool>();
			break;
		case "IsLockedByManager":
			CheckBlockedSetProperty("IsLockedByManager", proxyContext);
			draftTask.IsLockedByManager = node.ConvertTo<bool>();
			break;
		case "IsManual":
			CheckBlockedSetProperty("IsManual", proxyContext);
			draftTask.IsManual = node.ConvertTo<bool>();
			break;
		case "IsMarked":
			CheckBlockedSetProperty("IsMarked", proxyContext);
			draftTask.IsMarked = node.ConvertTo<bool>();
			break;
		case "IsMilestone":
			CheckBlockedSetProperty("IsMilestone", proxyContext);
			draftTask.IsMilestone = node.ConvertTo<bool>();
			break;
		case "LevelingAdjustsAssignments":
			CheckBlockedSetProperty("LevelingAdjustsAssignments", proxyContext);
			draftTask.LevelingAdjustsAssignments = node.ConvertTo<bool>();
			break;
		case "LevelingCanSplit":
			CheckBlockedSetProperty("LevelingCanSplit", proxyContext);
			draftTask.LevelingCanSplit = node.ConvertTo<bool>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			draftTask.Name = node.ConvertTo<string>();
			break;
		case "OutlineLevel":
			CheckBlockedSetProperty("OutlineLevel", proxyContext);
			draftTask.OutlineLevel = node.ConvertTo<int>();
			break;
		case "PercentComplete":
			CheckBlockedSetProperty("PercentComplete", proxyContext);
			draftTask.PercentComplete = node.ConvertTo<int>();
			break;
		case "PercentPhysicalWorkComplete":
			CheckBlockedSetProperty("PercentPhysicalWorkComplete", proxyContext);
			draftTask.PercentPhysicalWorkComplete = node.ConvertTo<int>();
			break;
		case "Priority":
			CheckBlockedSetProperty("Priority", proxyContext);
			draftTask.Priority = node.ConvertTo<int>();
			break;
		case "RemainingDuration":
			CheckBlockedSetProperty("RemainingDuration", proxyContext);
			draftTask.RemainingDuration = node.ConvertTo<string>();
			break;
		case "RemainingDurationMilliseconds":
			CheckBlockedSetProperty("RemainingDurationMilliseconds", proxyContext);
			draftTask.RemainingDurationMilliseconds = node.ConvertTo<int>();
			break;
		case "RemainingDurationTimeSpan":
			CheckBlockedSetProperty("RemainingDurationTimeSpan", proxyContext);
			draftTask.RemainingDurationTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Start":
			CheckBlockedSetProperty("Start", proxyContext);
			draftTask.Start = node.ConvertTo<DateTime>();
			break;
		case "StartText":
			CheckBlockedSetProperty("StartText", proxyContext);
			draftTask.StartText = node.ConvertTo<string>();
			break;
		case "StatusManager":
			CheckBlockedSetProperty("StatusManager", proxyContext);
			draftTask.StatusManager = node.ConvertTo<SPUser>();
			break;
		case "TaskType":
			CheckBlockedSetProperty("TaskType", proxyContext);
			draftTask.TaskType = node.ConvertTo<TaskType>();
			break;
		case "UsePercentPhysicalWorkComplete":
			CheckBlockedSetProperty("UsePercentPhysicalWorkComplete", proxyContext);
			draftTask.UsePercentPhysicalWorkComplete = node.ConvertTo<bool>();
			break;
		case "Work":
			CheckBlockedSetProperty("Work", proxyContext);
			draftTask.Work = node.ConvertTo<string>();
			break;
		case "WorkMilliseconds":
			CheckBlockedSetProperty("WorkMilliseconds", proxyContext);
			draftTask.WorkMilliseconds = node.ConvertTo<int>();
			break;
		case "WorkTimeSpan":
			CheckBlockedSetProperty("WorkTimeSpan", proxyContext);
			draftTask.WorkTimeSpan = node.ConvertTo<TimeSpan>();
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
		item = new MethodInformation
		{
			Name = "UpdateCustomFields",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UpdateCustomFields",
			WildcardPath = false,
			ReturnType = typeof(QueueJob),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "customFieldDictionary",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Dictionary<string, object>),
			ParameterODataType = ODataType.MultiValue,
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
			Name = "AddAfterId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "AddAfterId",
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
			PropertyType = typeof(DraftAssignmentCollection),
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			Name = "Deadline",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			Name = "IsManual",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			Name = "OutlineLevel",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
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
			PropertyType = typeof(DraftTask),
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
			Name = "ParentId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "ParentId",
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			PropertyType = typeof(DraftTaskLinkCollection),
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			PropertyType = typeof(DraftTaskLinkCollection),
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
			Name = "TaskType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TaskType),
			ReadOnly = false,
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
			ReadOnly = false,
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
