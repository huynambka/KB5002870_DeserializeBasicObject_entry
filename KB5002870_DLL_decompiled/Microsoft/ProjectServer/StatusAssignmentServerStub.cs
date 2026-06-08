using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(StatusAssignment), TargetTypeId = "{756f4346-380d-4951-aed0-a3ebfe083888}")]
internal class StatusAssignmentServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[32]
	{
		"ActualFinish", "ActualOvertime", "ActualOvertimeMilliseconds", "ActualOvertimeTimeSpan", "ActualStart", "ActualWork", "ActualWorkMilliseconds", "ActualWorkTimeSpan", "ApprovalStatus", "Comments",
		"Finish", "Id", "IsConfirmed", "Modified", "Name", "Overtime", "OvertimeMilliseconds", "OvertimeTimeSpan", "PercentComplete", "RegularWork",
		"RegularWorkMilliseconds", "RegularWorkTimeSpan", "RemainingOvertime", "RemainingOvertimeMilliseconds", "RemainingOvertimeTimeSpan", "RemainingWork", "RemainingWorkMilliseconds", "RemainingWorkTimeSpan", "Start", "Work",
		"WorkMilliseconds", "WorkTimeSpan"
	};

	private static string[] s_refProperties = new string[5] { "CustomFields", "History", "Project", "Resource", "Task" };

	private static Guid s_targetTypeId = new Guid("{756f4346-380d-4951-aed0-a3ebfe083888}");

	protected override Type TargetType => typeof(StatusAssignment);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.StatusAssignment";

	protected override bool HasExpandoFields => true;

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void SetCustomFieldValue_MethodProxy(StatusAssignment target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = DataConverter.ToObject(argument, proxyContext);
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void SubmitStatusUpdates_MethodProxy(StatusAssignment target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string comment = DataConverter.ToString(argument, proxyContext);
		target.SubmitStatusUpdates(comment);
	}

	private static void Update_MethodProxy(StatusAssignment target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(StatusAssignment target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static object GetFieldValue_MethodProxy(StatusAssignment target, XmlNodeList xmlargs, ProxyContext proxyContext)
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
		if (!(target is StatusAssignment target2))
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
		case "SubmitStatusUpdates":
			isVoid = true;
			CheckBlockedMethod("SubmitStatusUpdates", proxyContext);
			SubmitStatusUpdates_MethodProxy(target2, xmlargs, proxyContext);
			return null;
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
		if (!(target is StatusAssignment statusAssignment))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualFinish":
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			return statusAssignment.ActualFinish;
		case "ActualOvertime":
			CheckBlockedGetProperty("ActualOvertime", proxyContext);
			return statusAssignment.ActualOvertime;
		case "ActualOvertimeMilliseconds":
			CheckBlockedGetProperty("ActualOvertimeMilliseconds", proxyContext);
			return statusAssignment.ActualOvertimeMilliseconds;
		case "ActualOvertimeTimeSpan":
			CheckBlockedGetProperty("ActualOvertimeTimeSpan", proxyContext);
			return statusAssignment.ActualOvertimeTimeSpan;
		case "ActualStart":
			CheckBlockedGetProperty("ActualStart", proxyContext);
			return statusAssignment.ActualStart;
		case "ActualWork":
			CheckBlockedGetProperty("ActualWork", proxyContext);
			return statusAssignment.ActualWork;
		case "ActualWorkMilliseconds":
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			return statusAssignment.ActualWorkMilliseconds;
		case "ActualWorkTimeSpan":
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			return statusAssignment.ActualWorkTimeSpan;
		case "ApprovalStatus":
			CheckBlockedGetProperty("ApprovalStatus", proxyContext);
			return statusAssignment.ApprovalStatus;
		case "Comments":
			CheckBlockedGetProperty("Comments", proxyContext);
			return statusAssignment.Comments;
		case "CustomFields":
			CheckBlockedGetProperty("CustomFields", proxyContext);
			return statusAssignment.CustomFields;
		case "Finish":
			CheckBlockedGetProperty("Finish", proxyContext);
			return statusAssignment.Finish;
		case "History":
			CheckBlockedGetProperty("History", proxyContext);
			return statusAssignment.History;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return statusAssignment.Id;
		case "IsConfirmed":
			CheckBlockedGetProperty("IsConfirmed", proxyContext);
			return statusAssignment.IsConfirmed;
		case "Modified":
			CheckBlockedGetProperty("Modified", proxyContext);
			return statusAssignment.Modified;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return statusAssignment.Name;
		case "Overtime":
			CheckBlockedGetProperty("Overtime", proxyContext);
			return statusAssignment.Overtime;
		case "OvertimeMilliseconds":
			CheckBlockedGetProperty("OvertimeMilliseconds", proxyContext);
			return statusAssignment.OvertimeMilliseconds;
		case "OvertimeTimeSpan":
			CheckBlockedGetProperty("OvertimeTimeSpan", proxyContext);
			return statusAssignment.OvertimeTimeSpan;
		case "PercentComplete":
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			return statusAssignment.PercentComplete;
		case "Project":
			CheckBlockedGetProperty("Project", proxyContext);
			return statusAssignment.Project;
		case "RegularWork":
			CheckBlockedGetProperty("RegularWork", proxyContext);
			return statusAssignment.RegularWork;
		case "RegularWorkMilliseconds":
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			return statusAssignment.RegularWorkMilliseconds;
		case "RegularWorkTimeSpan":
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			return statusAssignment.RegularWorkTimeSpan;
		case "RemainingOvertime":
			CheckBlockedGetProperty("RemainingOvertime", proxyContext);
			return statusAssignment.RemainingOvertime;
		case "RemainingOvertimeMilliseconds":
			CheckBlockedGetProperty("RemainingOvertimeMilliseconds", proxyContext);
			return statusAssignment.RemainingOvertimeMilliseconds;
		case "RemainingOvertimeTimeSpan":
			CheckBlockedGetProperty("RemainingOvertimeTimeSpan", proxyContext);
			return statusAssignment.RemainingOvertimeTimeSpan;
		case "RemainingWork":
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			return statusAssignment.RemainingWork;
		case "RemainingWorkMilliseconds":
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			return statusAssignment.RemainingWorkMilliseconds;
		case "RemainingWorkTimeSpan":
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			return statusAssignment.RemainingWorkTimeSpan;
		case "Resource":
			CheckBlockedGetProperty("Resource", proxyContext);
			return statusAssignment.Resource;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return statusAssignment.Start;
		case "Task":
			CheckBlockedGetProperty("Task", proxyContext);
			return statusAssignment.Task;
		case "Work":
			CheckBlockedGetProperty("Work", proxyContext);
			return statusAssignment.Work;
		case "WorkMilliseconds":
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			return statusAssignment.WorkMilliseconds;
		case "WorkTimeSpan":
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			return statusAssignment.WorkTimeSpan;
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
		if (!(target is StatusAssignment statusAssignment))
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
		case "ActualFinish":
			CheckBlockedSetProperty("ActualFinish", proxyContext);
			statusAssignment.ActualFinish = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ActualOvertime":
			CheckBlockedSetProperty("ActualOvertime", proxyContext);
			statusAssignment.ActualOvertime = DataConverter.ToString(node, proxyContext);
			break;
		case "ActualOvertimeMilliseconds":
			CheckBlockedSetProperty("ActualOvertimeMilliseconds", proxyContext);
			statusAssignment.ActualOvertimeMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "ActualOvertimeTimeSpan":
			CheckBlockedSetProperty("ActualOvertimeTimeSpan", proxyContext);
			statusAssignment.ActualOvertimeTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "ActualStart":
			CheckBlockedSetProperty("ActualStart", proxyContext);
			statusAssignment.ActualStart = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ActualWork":
			CheckBlockedSetProperty("ActualWork", proxyContext);
			statusAssignment.ActualWork = DataConverter.ToString(node, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			CheckBlockedSetProperty("ActualWorkMilliseconds", proxyContext);
			statusAssignment.ActualWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			CheckBlockedSetProperty("ActualWorkTimeSpan", proxyContext);
			statusAssignment.ActualWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Comments":
			CheckBlockedSetProperty("Comments", proxyContext);
			statusAssignment.Comments = DataConverter.ToString(node, proxyContext);
			break;
		case "Finish":
			CheckBlockedSetProperty("Finish", proxyContext);
			statusAssignment.Finish = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "IsConfirmed":
			CheckBlockedSetProperty("IsConfirmed", proxyContext);
			statusAssignment.IsConfirmed = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			statusAssignment.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "Overtime":
			CheckBlockedSetProperty("Overtime", proxyContext);
			statusAssignment.Overtime = DataConverter.ToString(node, proxyContext);
			break;
		case "OvertimeMilliseconds":
			CheckBlockedSetProperty("OvertimeMilliseconds", proxyContext);
			statusAssignment.OvertimeMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "OvertimeTimeSpan":
			CheckBlockedSetProperty("OvertimeTimeSpan", proxyContext);
			statusAssignment.OvertimeTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "PercentComplete":
			CheckBlockedSetProperty("PercentComplete", proxyContext);
			statusAssignment.PercentComplete = DataConverter.ToInt16(node, proxyContext);
			break;
		case "RegularWork":
			CheckBlockedSetProperty("RegularWork", proxyContext);
			statusAssignment.RegularWork = DataConverter.ToString(node, proxyContext);
			break;
		case "RegularWorkMilliseconds":
			CheckBlockedSetProperty("RegularWorkMilliseconds", proxyContext);
			statusAssignment.RegularWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RegularWorkTimeSpan":
			CheckBlockedSetProperty("RegularWorkTimeSpan", proxyContext);
			statusAssignment.RegularWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "RemainingOvertime":
			CheckBlockedSetProperty("RemainingOvertime", proxyContext);
			statusAssignment.RemainingOvertime = DataConverter.ToString(node, proxyContext);
			break;
		case "RemainingOvertimeMilliseconds":
			CheckBlockedSetProperty("RemainingOvertimeMilliseconds", proxyContext);
			statusAssignment.RemainingOvertimeMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RemainingOvertimeTimeSpan":
			CheckBlockedSetProperty("RemainingOvertimeTimeSpan", proxyContext);
			statusAssignment.RemainingOvertimeTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "RemainingWork":
			CheckBlockedSetProperty("RemainingWork", proxyContext);
			statusAssignment.RemainingWork = DataConverter.ToString(node, proxyContext);
			break;
		case "RemainingWorkMilliseconds":
			CheckBlockedSetProperty("RemainingWorkMilliseconds", proxyContext);
			statusAssignment.RemainingWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RemainingWorkTimeSpan":
			CheckBlockedSetProperty("RemainingWorkTimeSpan", proxyContext);
			statusAssignment.RemainingWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Start":
			CheckBlockedSetProperty("Start", proxyContext);
			statusAssignment.Start = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "Work":
			CheckBlockedSetProperty("Work", proxyContext);
			statusAssignment.Work = DataConverter.ToString(node, proxyContext);
			break;
		case "WorkMilliseconds":
			CheckBlockedSetProperty("WorkMilliseconds", proxyContext);
			statusAssignment.WorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "WorkTimeSpan":
			CheckBlockedSetProperty("WorkTimeSpan", proxyContext);
			statusAssignment.WorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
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
		if (!(target is StatusAssignment statusAssignment))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ActualFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, statusAssignment.ActualFinish, proxyContext);
			break;
		case "ActualOvertime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertime", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusAssignment.ActualOvertime, proxyContext);
			break;
		case "ActualOvertimeMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusAssignment.ActualOvertimeMilliseconds, proxyContext);
			break;
		case "ActualOvertimeTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusAssignment.ActualOvertimeTimeSpan, proxyContext);
			break;
		case "ActualStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, statusAssignment.ActualStart, proxyContext);
			break;
		case "ActualWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusAssignment.ActualWork, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusAssignment.ActualWorkMilliseconds, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusAssignment.ActualWorkTimeSpan, proxyContext);
			break;
		case "ApprovalStatus":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ApprovalStatus", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, statusAssignment.ApprovalStatus, proxyContext);
			break;
		case "Comments":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Comments", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusAssignment.Comments, proxyContext);
			break;
		case "CustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, statusAssignment.CustomFields, field.ObjectQuery, proxyContext);
			break;
		case "Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Finish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, statusAssignment.Finish, proxyContext);
			break;
		case "History":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("History", proxyContext);
			flag = true;
			WriteQueryResult(writer, statusAssignment.History, field.ObjectQuery, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, statusAssignment.Id, proxyContext);
			break;
		case "IsConfirmed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsConfirmed", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, statusAssignment.IsConfirmed, proxyContext);
			break;
		case "Modified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Modified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, statusAssignment.Modified, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusAssignment.Name, proxyContext);
			break;
		case "Overtime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Overtime", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusAssignment.Overtime, proxyContext);
			break;
		case "OvertimeMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusAssignment.OvertimeMilliseconds, proxyContext);
			break;
		case "OvertimeTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusAssignment.OvertimeTimeSpan, proxyContext);
			break;
		case "PercentComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, statusAssignment.PercentComplete, proxyContext);
			break;
		case "Project":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Project", proxyContext);
			flag = true;
			WriteQueryResult(writer, statusAssignment.Project, field.ObjectQuery, proxyContext);
			break;
		case "RegularWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusAssignment.RegularWork, proxyContext);
			break;
		case "RegularWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusAssignment.RegularWorkMilliseconds, proxyContext);
			break;
		case "RegularWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusAssignment.RegularWorkTimeSpan, proxyContext);
			break;
		case "RemainingOvertime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertime", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusAssignment.RemainingOvertime, proxyContext);
			break;
		case "RemainingOvertimeMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusAssignment.RemainingOvertimeMilliseconds, proxyContext);
			break;
		case "RemainingOvertimeTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusAssignment.RemainingOvertimeTimeSpan, proxyContext);
			break;
		case "RemainingWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusAssignment.RemainingWork, proxyContext);
			break;
		case "RemainingWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusAssignment.RemainingWorkMilliseconds, proxyContext);
			break;
		case "RemainingWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusAssignment.RemainingWorkTimeSpan, proxyContext);
			break;
		case "Resource":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Resource", proxyContext);
			flag = true;
			WriteQueryResult(writer, statusAssignment.Resource, field.ObjectQuery, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, statusAssignment.Start, proxyContext);
			break;
		case "Task":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Task", proxyContext);
			flag = true;
			WriteQueryResult(writer, statusAssignment.Task, field.ObjectQuery, proxyContext);
			break;
		case "Work":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Work", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusAssignment.Work, proxyContext);
			break;
		case "WorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusAssignment.WorkMilliseconds, proxyContext);
			break;
		case "WorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusAssignment.WorkTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is StatusAssignment statusAssignment)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			writer.WriteName("ActualFinish");
			proxyContext.BeginPerformanceMarker("ActualFinish");
			DataConverter.WriteDateTime(writer, statusAssignment.ActualFinish, proxyContext);
			proxyContext.EndPerformanceMarker("ActualFinish");
			CheckBlockedGetProperty("ActualOvertime", proxyContext);
			writer.WriteName("ActualOvertime");
			proxyContext.BeginPerformanceMarker("ActualOvertime");
			DataConverter.WriteString(writer, statusAssignment.ActualOvertime, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertime");
			CheckBlockedGetProperty("ActualOvertimeMilliseconds", proxyContext);
			writer.WriteName("ActualOvertimeMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualOvertimeMilliseconds");
			DataConverter.WriteInt32(writer, statusAssignment.ActualOvertimeMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeMilliseconds");
			CheckBlockedGetProperty("ActualOvertimeTimeSpan", proxyContext);
			writer.WriteName("ActualOvertimeTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualOvertimeTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusAssignment.ActualOvertimeTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeTimeSpan");
			CheckBlockedGetProperty("ActualStart", proxyContext);
			writer.WriteName("ActualStart");
			proxyContext.BeginPerformanceMarker("ActualStart");
			DataConverter.WriteDateTime(writer, statusAssignment.ActualStart, proxyContext);
			proxyContext.EndPerformanceMarker("ActualStart");
			CheckBlockedGetProperty("ActualWork", proxyContext);
			writer.WriteName("ActualWork");
			proxyContext.BeginPerformanceMarker("ActualWork");
			DataConverter.WriteString(writer, statusAssignment.ActualWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWork");
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			writer.WriteName("ActualWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualWorkMilliseconds");
			DataConverter.WriteInt32(writer, statusAssignment.ActualWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkMilliseconds");
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			writer.WriteName("ActualWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusAssignment.ActualWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkTimeSpan");
			CheckBlockedGetProperty("ApprovalStatus", proxyContext);
			writer.WriteName("ApprovalStatus");
			proxyContext.BeginPerformanceMarker("ApprovalStatus");
			DataConverter.WriteEnum(writer, statusAssignment.ApprovalStatus, proxyContext);
			proxyContext.EndPerformanceMarker("ApprovalStatus");
			CheckBlockedGetProperty("Comments", proxyContext);
			writer.WriteName("Comments");
			proxyContext.BeginPerformanceMarker("Comments");
			DataConverter.WriteString(writer, statusAssignment.Comments, proxyContext);
			proxyContext.EndPerformanceMarker("Comments");
			CheckBlockedGetProperty("Finish", proxyContext);
			writer.WriteName("Finish");
			proxyContext.BeginPerformanceMarker("Finish");
			DataConverter.WriteDateTime(writer, statusAssignment.Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Finish");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, statusAssignment.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsConfirmed", proxyContext);
			writer.WriteName("IsConfirmed");
			proxyContext.BeginPerformanceMarker("IsConfirmed");
			DataConverter.WriteBoolean(writer, statusAssignment.IsConfirmed, proxyContext);
			proxyContext.EndPerformanceMarker("IsConfirmed");
			CheckBlockedGetProperty("Modified", proxyContext);
			writer.WriteName("Modified");
			proxyContext.BeginPerformanceMarker("Modified");
			DataConverter.WriteDateTime(writer, statusAssignment.Modified, proxyContext);
			proxyContext.EndPerformanceMarker("Modified");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, statusAssignment.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("Overtime", proxyContext);
			writer.WriteName("Overtime");
			proxyContext.BeginPerformanceMarker("Overtime");
			DataConverter.WriteString(writer, statusAssignment.Overtime, proxyContext);
			proxyContext.EndPerformanceMarker("Overtime");
			CheckBlockedGetProperty("OvertimeMilliseconds", proxyContext);
			writer.WriteName("OvertimeMilliseconds");
			proxyContext.BeginPerformanceMarker("OvertimeMilliseconds");
			DataConverter.WriteInt32(writer, statusAssignment.OvertimeMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeMilliseconds");
			CheckBlockedGetProperty("OvertimeTimeSpan", proxyContext);
			writer.WriteName("OvertimeTimeSpan");
			proxyContext.BeginPerformanceMarker("OvertimeTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusAssignment.OvertimeTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeTimeSpan");
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			writer.WriteName("PercentComplete");
			proxyContext.BeginPerformanceMarker("PercentComplete");
			DataConverter.WriteInt16(writer, statusAssignment.PercentComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentComplete");
			CheckBlockedGetProperty("RegularWork", proxyContext);
			writer.WriteName("RegularWork");
			proxyContext.BeginPerformanceMarker("RegularWork");
			DataConverter.WriteString(writer, statusAssignment.RegularWork, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWork");
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			writer.WriteName("RegularWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RegularWorkMilliseconds");
			DataConverter.WriteInt32(writer, statusAssignment.RegularWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkMilliseconds");
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			writer.WriteName("RegularWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RegularWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusAssignment.RegularWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkTimeSpan");
			CheckBlockedGetProperty("RemainingOvertime", proxyContext);
			writer.WriteName("RemainingOvertime");
			proxyContext.BeginPerformanceMarker("RemainingOvertime");
			DataConverter.WriteString(writer, statusAssignment.RemainingOvertime, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertime");
			CheckBlockedGetProperty("RemainingOvertimeMilliseconds", proxyContext);
			writer.WriteName("RemainingOvertimeMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeMilliseconds");
			DataConverter.WriteInt32(writer, statusAssignment.RemainingOvertimeMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeMilliseconds");
			CheckBlockedGetProperty("RemainingOvertimeTimeSpan", proxyContext);
			writer.WriteName("RemainingOvertimeTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusAssignment.RemainingOvertimeTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeTimeSpan");
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			writer.WriteName("RemainingWork");
			proxyContext.BeginPerformanceMarker("RemainingWork");
			DataConverter.WriteString(writer, statusAssignment.RemainingWork, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWork");
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			writer.WriteName("RemainingWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingWorkMilliseconds");
			DataConverter.WriteInt32(writer, statusAssignment.RemainingWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkMilliseconds");
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			writer.WriteName("RemainingWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusAssignment.RemainingWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkTimeSpan");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, statusAssignment.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
			CheckBlockedGetProperty("Work", proxyContext);
			writer.WriteName("Work");
			proxyContext.BeginPerformanceMarker("Work");
			DataConverter.WriteString(writer, statusAssignment.Work, proxyContext);
			proxyContext.EndPerformanceMarker("Work");
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			writer.WriteName("WorkMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkMilliseconds");
			DataConverter.WriteInt32(writer, statusAssignment.WorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkMilliseconds");
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			writer.WriteName("WorkTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusAssignment.WorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("WorkTimeSpan");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is StatusAssignment statusAssignment))
		{
			return null;
		}
		return "ed60d25d-1efd-4337-8c98-5123b227f97e:" + statusAssignment.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is StatusAssignment statusAssignment))
		{
			return null;
		}
		return statusAssignment.UrlPath;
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
		if (!(target is StatusAssignment statusAssignment))
		{
			return null;
		}
		return statusAssignment.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is StatusAssignment statusAssignment))
		{
			return null;
		}
		return statusAssignment.GetCustomFieldValue(fieldName);
	}

	private static void SetCustomFieldValue_MethodProxy(StatusAssignment target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = argument.ConvertTo<object>();
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void SubmitStatusUpdates_MethodProxy(StatusAssignment target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string comment = argument.ConvertTo<string>();
		target.SubmitStatusUpdates(comment);
	}

	private static void Update_MethodProxy(StatusAssignment target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(StatusAssignment target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static object GetFieldValue_MethodProxy(StatusAssignment target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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
		if (!(target is StatusAssignment target2))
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
		case "SubmitStatusUpdates":
			isVoid = true;
			CheckBlockedMethod("SubmitStatusUpdates", proxyContext);
			SubmitStatusUpdates_MethodProxy(target2, xmlargs, proxyContext);
			return null;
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
		if (!(target is StatusAssignment statusAssignment))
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
		case "ActualFinish":
			CheckBlockedSetProperty("ActualFinish", proxyContext);
			statusAssignment.ActualFinish = node.ConvertTo<DateTime>();
			break;
		case "ActualOvertime":
			CheckBlockedSetProperty("ActualOvertime", proxyContext);
			statusAssignment.ActualOvertime = node.ConvertTo<string>();
			break;
		case "ActualOvertimeMilliseconds":
			CheckBlockedSetProperty("ActualOvertimeMilliseconds", proxyContext);
			statusAssignment.ActualOvertimeMilliseconds = node.ConvertTo<int>();
			break;
		case "ActualOvertimeTimeSpan":
			CheckBlockedSetProperty("ActualOvertimeTimeSpan", proxyContext);
			statusAssignment.ActualOvertimeTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "ActualStart":
			CheckBlockedSetProperty("ActualStart", proxyContext);
			statusAssignment.ActualStart = node.ConvertTo<DateTime>();
			break;
		case "ActualWork":
			CheckBlockedSetProperty("ActualWork", proxyContext);
			statusAssignment.ActualWork = node.ConvertTo<string>();
			break;
		case "ActualWorkMilliseconds":
			CheckBlockedSetProperty("ActualWorkMilliseconds", proxyContext);
			statusAssignment.ActualWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "ActualWorkTimeSpan":
			CheckBlockedSetProperty("ActualWorkTimeSpan", proxyContext);
			statusAssignment.ActualWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Comments":
			CheckBlockedSetProperty("Comments", proxyContext);
			statusAssignment.Comments = node.ConvertTo<string>();
			break;
		case "Finish":
			CheckBlockedSetProperty("Finish", proxyContext);
			statusAssignment.Finish = node.ConvertTo<DateTime>();
			break;
		case "IsConfirmed":
			CheckBlockedSetProperty("IsConfirmed", proxyContext);
			statusAssignment.IsConfirmed = node.ConvertTo<bool>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			statusAssignment.Name = node.ConvertTo<string>();
			break;
		case "Overtime":
			CheckBlockedSetProperty("Overtime", proxyContext);
			statusAssignment.Overtime = node.ConvertTo<string>();
			break;
		case "OvertimeMilliseconds":
			CheckBlockedSetProperty("OvertimeMilliseconds", proxyContext);
			statusAssignment.OvertimeMilliseconds = node.ConvertTo<int>();
			break;
		case "OvertimeTimeSpan":
			CheckBlockedSetProperty("OvertimeTimeSpan", proxyContext);
			statusAssignment.OvertimeTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "PercentComplete":
			CheckBlockedSetProperty("PercentComplete", proxyContext);
			statusAssignment.PercentComplete = node.ConvertTo<short>();
			break;
		case "RegularWork":
			CheckBlockedSetProperty("RegularWork", proxyContext);
			statusAssignment.RegularWork = node.ConvertTo<string>();
			break;
		case "RegularWorkMilliseconds":
			CheckBlockedSetProperty("RegularWorkMilliseconds", proxyContext);
			statusAssignment.RegularWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "RegularWorkTimeSpan":
			CheckBlockedSetProperty("RegularWorkTimeSpan", proxyContext);
			statusAssignment.RegularWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "RemainingOvertime":
			CheckBlockedSetProperty("RemainingOvertime", proxyContext);
			statusAssignment.RemainingOvertime = node.ConvertTo<string>();
			break;
		case "RemainingOvertimeMilliseconds":
			CheckBlockedSetProperty("RemainingOvertimeMilliseconds", proxyContext);
			statusAssignment.RemainingOvertimeMilliseconds = node.ConvertTo<int>();
			break;
		case "RemainingOvertimeTimeSpan":
			CheckBlockedSetProperty("RemainingOvertimeTimeSpan", proxyContext);
			statusAssignment.RemainingOvertimeTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "RemainingWork":
			CheckBlockedSetProperty("RemainingWork", proxyContext);
			statusAssignment.RemainingWork = node.ConvertTo<string>();
			break;
		case "RemainingWorkMilliseconds":
			CheckBlockedSetProperty("RemainingWorkMilliseconds", proxyContext);
			statusAssignment.RemainingWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "RemainingWorkTimeSpan":
			CheckBlockedSetProperty("RemainingWorkTimeSpan", proxyContext);
			statusAssignment.RemainingWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Start":
			CheckBlockedSetProperty("Start", proxyContext);
			statusAssignment.Start = node.ConvertTo<DateTime>();
			break;
		case "Work":
			CheckBlockedSetProperty("Work", proxyContext);
			statusAssignment.Work = node.ConvertTo<string>();
			break;
		case "WorkMilliseconds":
			CheckBlockedSetProperty("WorkMilliseconds", proxyContext);
			statusAssignment.WorkMilliseconds = node.ConvertTo<int>();
			break;
		case "WorkTimeSpan":
			CheckBlockedSetProperty("WorkTimeSpan", proxyContext);
			statusAssignment.WorkTimeSpan = node.ConvertTo<TimeSpan>();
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
			Name = "SubmitStatusUpdates",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SubmitStatusUpdates",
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
			Name = "ActualOvertime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActualOvertime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualOvertimeMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ActualOvertimeMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualOvertimeTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "ActualOvertimeTimeSpan",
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
			Name = "ApprovalStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TaskManagement.StatusApprovalType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = TaskManagement.StatusApprovalType.None,
			OriginalName = "ApprovalStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Comments",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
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
			Name = "CustomFields",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CustomFieldCollection),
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
			Name = "History",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StatusAssignmentHistoryLineCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "History",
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
			Name = "IsConfirmed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsConfirmed",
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
			Name = "Overtime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Overtime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "OvertimeMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "OvertimeTimeSpan",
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
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "PercentComplete",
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
			PropertyType = typeof(PublishedProject),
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
			Name = "RemainingOvertime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RemainingOvertime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingOvertimeMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RemainingOvertimeMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingOvertimeTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "RemainingOvertimeTimeSpan",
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
			PropertyType = typeof(EnterpriseResource),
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
			Name = "Task",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StatusTask),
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
