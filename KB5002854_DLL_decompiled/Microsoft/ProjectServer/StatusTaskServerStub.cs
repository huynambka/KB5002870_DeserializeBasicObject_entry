using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(StatusTask), TargetTypeId = "{cfadbef1-75e7-4a58-a7c8-9d5fd7de8ebf}")]
internal class StatusTaskServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[34]
	{
		"ActualWork", "ActualWorkMilliseconds", "ActualWorkTimeSpan", "Deadline", "Duration", "DurationMilliseconds", "DurationTimeSpan", "Finish", "Id", "Name",
		"Overtime", "OvertimeMilliseconds", "OvertimeTimeSpan", "PercentComplete", "PercentWorkComplete", "PhysicalPercentComplete", "ProjectTaskId", "RegularWork", "RegularWorkMilliseconds", "RegularWorkTimeSpan",
		"RemainingDuration", "RemainingDurationMilliseconds", "RemainingDurationTimeSpan", "RemainingOvertime", "RemainingOvertimeMilliseconds", "RemainingOvertimeTimeSpan", "RemainingWork", "RemainingWorkMilliseconds", "RemainingWorkTimeSpan", "Resume",
		"Start", "Work", "WorkMilliseconds", "WorkTimeSpan"
	};

	private static string[] s_refProperties = new string[2] { "CustomFields", "StatusManager" };

	private static Guid s_targetTypeId = new Guid("{cfadbef1-75e7-4a58-a7c8-9d5fd7de8ebf}");

	protected override Type TargetType => typeof(StatusTask);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.StatusTask";

	protected override bool HasExpandoFields => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static object GetFieldValue_MethodProxy(StatusTask target, XmlNodeList xmlargs, ProxyContext proxyContext)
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
		if (!(target is StatusTask target2))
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
		if (!(target is StatusTask statusTask))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualWork":
			CheckBlockedGetProperty("ActualWork", proxyContext);
			return statusTask.ActualWork;
		case "ActualWorkMilliseconds":
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			return statusTask.ActualWorkMilliseconds;
		case "ActualWorkTimeSpan":
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			return statusTask.ActualWorkTimeSpan;
		case "CustomFields":
			CheckBlockedGetProperty("CustomFields", proxyContext);
			return statusTask.CustomFields;
		case "Deadline":
			CheckBlockedGetProperty("Deadline", proxyContext);
			return statusTask.Deadline;
		case "Duration":
			CheckBlockedGetProperty("Duration", proxyContext);
			return statusTask.Duration;
		case "DurationMilliseconds":
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			return statusTask.DurationMilliseconds;
		case "DurationTimeSpan":
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			return statusTask.DurationTimeSpan;
		case "Finish":
			CheckBlockedGetProperty("Finish", proxyContext);
			return statusTask.Finish;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return statusTask.Id;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return statusTask.Name;
		case "Overtime":
			CheckBlockedGetProperty("Overtime", proxyContext);
			return statusTask.Overtime;
		case "OvertimeMilliseconds":
			CheckBlockedGetProperty("OvertimeMilliseconds", proxyContext);
			return statusTask.OvertimeMilliseconds;
		case "OvertimeTimeSpan":
			CheckBlockedGetProperty("OvertimeTimeSpan", proxyContext);
			return statusTask.OvertimeTimeSpan;
		case "PercentComplete":
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			return statusTask.PercentComplete;
		case "PercentWorkComplete":
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			return statusTask.PercentWorkComplete;
		case "PhysicalPercentComplete":
			CheckBlockedGetProperty("PhysicalPercentComplete", proxyContext);
			return statusTask.PhysicalPercentComplete;
		case "ProjectTaskId":
			CheckBlockedGetProperty("ProjectTaskId", proxyContext);
			return statusTask.ProjectTaskId;
		case "RegularWork":
			CheckBlockedGetProperty("RegularWork", proxyContext);
			return statusTask.RegularWork;
		case "RegularWorkMilliseconds":
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			return statusTask.RegularWorkMilliseconds;
		case "RegularWorkTimeSpan":
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			return statusTask.RegularWorkTimeSpan;
		case "RemainingDuration":
			CheckBlockedGetProperty("RemainingDuration", proxyContext);
			return statusTask.RemainingDuration;
		case "RemainingDurationMilliseconds":
			CheckBlockedGetProperty("RemainingDurationMilliseconds", proxyContext);
			return statusTask.RemainingDurationMilliseconds;
		case "RemainingDurationTimeSpan":
			CheckBlockedGetProperty("RemainingDurationTimeSpan", proxyContext);
			return statusTask.RemainingDurationTimeSpan;
		case "RemainingOvertime":
			CheckBlockedGetProperty("RemainingOvertime", proxyContext);
			return statusTask.RemainingOvertime;
		case "RemainingOvertimeMilliseconds":
			CheckBlockedGetProperty("RemainingOvertimeMilliseconds", proxyContext);
			return statusTask.RemainingOvertimeMilliseconds;
		case "RemainingOvertimeTimeSpan":
			CheckBlockedGetProperty("RemainingOvertimeTimeSpan", proxyContext);
			return statusTask.RemainingOvertimeTimeSpan;
		case "RemainingWork":
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			return statusTask.RemainingWork;
		case "RemainingWorkMilliseconds":
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			return statusTask.RemainingWorkMilliseconds;
		case "RemainingWorkTimeSpan":
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			return statusTask.RemainingWorkTimeSpan;
		case "Resume":
			CheckBlockedGetProperty("Resume", proxyContext);
			return statusTask.Resume;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return statusTask.Start;
		case "StatusManager":
			CheckBlockedGetProperty("StatusManager", proxyContext);
			return statusTask.StatusManager;
		case "Work":
			CheckBlockedGetProperty("Work", proxyContext);
			return statusTask.Work;
		case "WorkMilliseconds":
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			return statusTask.WorkMilliseconds;
		case "WorkTimeSpan":
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			return statusTask.WorkTimeSpan;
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
		if (!(target is StatusTask statusTask))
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
		case "ActualWork":
			CheckBlockedSetProperty("ActualWork", proxyContext);
			statusTask.ActualWork = DataConverter.ToString(node, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			CheckBlockedSetProperty("ActualWorkMilliseconds", proxyContext);
			statusTask.ActualWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			CheckBlockedSetProperty("ActualWorkTimeSpan", proxyContext);
			statusTask.ActualWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Deadline":
			CheckBlockedSetProperty("Deadline", proxyContext);
			statusTask.Deadline = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "Duration":
			CheckBlockedSetProperty("Duration", proxyContext);
			statusTask.Duration = DataConverter.ToString(node, proxyContext);
			break;
		case "DurationMilliseconds":
			CheckBlockedSetProperty("DurationMilliseconds", proxyContext);
			statusTask.DurationMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "DurationTimeSpan":
			CheckBlockedSetProperty("DurationTimeSpan", proxyContext);
			statusTask.DurationTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Finish":
			CheckBlockedSetProperty("Finish", proxyContext);
			statusTask.Finish = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			statusTask.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "Overtime":
			CheckBlockedSetProperty("Overtime", proxyContext);
			statusTask.Overtime = DataConverter.ToString(node, proxyContext);
			break;
		case "OvertimeMilliseconds":
			CheckBlockedSetProperty("OvertimeMilliseconds", proxyContext);
			statusTask.OvertimeMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "OvertimeTimeSpan":
			CheckBlockedSetProperty("OvertimeTimeSpan", proxyContext);
			statusTask.OvertimeTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "PercentComplete":
			CheckBlockedSetProperty("PercentComplete", proxyContext);
			statusTask.PercentComplete = DataConverter.ToInt16(node, proxyContext);
			break;
		case "PercentWorkComplete":
			CheckBlockedSetProperty("PercentWorkComplete", proxyContext);
			statusTask.PercentWorkComplete = DataConverter.ToInt16(node, proxyContext);
			break;
		case "PhysicalPercentComplete":
			CheckBlockedSetProperty("PhysicalPercentComplete", proxyContext);
			statusTask.PhysicalPercentComplete = DataConverter.ToInt16(node, proxyContext);
			break;
		case "RegularWork":
			CheckBlockedSetProperty("RegularWork", proxyContext);
			statusTask.RegularWork = DataConverter.ToString(node, proxyContext);
			break;
		case "RegularWorkMilliseconds":
			CheckBlockedSetProperty("RegularWorkMilliseconds", proxyContext);
			statusTask.RegularWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RegularWorkTimeSpan":
			CheckBlockedSetProperty("RegularWorkTimeSpan", proxyContext);
			statusTask.RegularWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "RemainingDuration":
			CheckBlockedSetProperty("RemainingDuration", proxyContext);
			statusTask.RemainingDuration = DataConverter.ToString(node, proxyContext);
			break;
		case "RemainingDurationMilliseconds":
			CheckBlockedSetProperty("RemainingDurationMilliseconds", proxyContext);
			statusTask.RemainingDurationMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RemainingDurationTimeSpan":
			CheckBlockedSetProperty("RemainingDurationTimeSpan", proxyContext);
			statusTask.RemainingDurationTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "RemainingOvertime":
			CheckBlockedSetProperty("RemainingOvertime", proxyContext);
			statusTask.RemainingOvertime = DataConverter.ToString(node, proxyContext);
			break;
		case "RemainingOvertimeMilliseconds":
			CheckBlockedSetProperty("RemainingOvertimeMilliseconds", proxyContext);
			statusTask.RemainingOvertimeMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RemainingOvertimeTimeSpan":
			CheckBlockedSetProperty("RemainingOvertimeTimeSpan", proxyContext);
			statusTask.RemainingOvertimeTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "RemainingWork":
			CheckBlockedSetProperty("RemainingWork", proxyContext);
			statusTask.RemainingWork = DataConverter.ToString(node, proxyContext);
			break;
		case "RemainingWorkMilliseconds":
			CheckBlockedSetProperty("RemainingWorkMilliseconds", proxyContext);
			statusTask.RemainingWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RemainingWorkTimeSpan":
			CheckBlockedSetProperty("RemainingWorkTimeSpan", proxyContext);
			statusTask.RemainingWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Resume":
			CheckBlockedSetProperty("Resume", proxyContext);
			statusTask.Resume = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "Start":
			CheckBlockedSetProperty("Start", proxyContext);
			statusTask.Start = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "Work":
			CheckBlockedSetProperty("Work", proxyContext);
			statusTask.Work = DataConverter.ToString(node, proxyContext);
			break;
		case "WorkMilliseconds":
			CheckBlockedSetProperty("WorkMilliseconds", proxyContext);
			statusTask.WorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "WorkTimeSpan":
			CheckBlockedSetProperty("WorkTimeSpan", proxyContext);
			statusTask.WorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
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
		if (!(target is StatusTask statusTask))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ActualWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusTask.ActualWork, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusTask.ActualWorkMilliseconds, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusTask.ActualWorkTimeSpan, proxyContext);
			break;
		case "CustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, statusTask.CustomFields, field.ObjectQuery, proxyContext);
			break;
		case "Deadline":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Deadline", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, statusTask.Deadline, proxyContext);
			break;
		case "Duration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Duration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusTask.Duration, proxyContext);
			break;
		case "DurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusTask.DurationMilliseconds, proxyContext);
			break;
		case "DurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusTask.DurationTimeSpan, proxyContext);
			break;
		case "Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Finish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, statusTask.Finish, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, statusTask.Id, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusTask.Name, proxyContext);
			break;
		case "Overtime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Overtime", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusTask.Overtime, proxyContext);
			break;
		case "OvertimeMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusTask.OvertimeMilliseconds, proxyContext);
			break;
		case "OvertimeTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusTask.OvertimeTimeSpan, proxyContext);
			break;
		case "PercentComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, statusTask.PercentComplete, proxyContext);
			break;
		case "PercentWorkComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, statusTask.PercentWorkComplete, proxyContext);
			break;
		case "PhysicalPercentComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PhysicalPercentComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, statusTask.PhysicalPercentComplete, proxyContext);
			break;
		case "ProjectTaskId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectTaskId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, statusTask.ProjectTaskId, proxyContext);
			break;
		case "RegularWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusTask.RegularWork, proxyContext);
			break;
		case "RegularWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusTask.RegularWorkMilliseconds, proxyContext);
			break;
		case "RegularWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusTask.RegularWorkTimeSpan, proxyContext);
			break;
		case "RemainingDuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingDuration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusTask.RemainingDuration, proxyContext);
			break;
		case "RemainingDurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingDurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusTask.RemainingDurationMilliseconds, proxyContext);
			break;
		case "RemainingDurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingDurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusTask.RemainingDurationTimeSpan, proxyContext);
			break;
		case "RemainingOvertime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertime", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusTask.RemainingOvertime, proxyContext);
			break;
		case "RemainingOvertimeMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusTask.RemainingOvertimeMilliseconds, proxyContext);
			break;
		case "RemainingOvertimeTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusTask.RemainingOvertimeTimeSpan, proxyContext);
			break;
		case "RemainingWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusTask.RemainingWork, proxyContext);
			break;
		case "RemainingWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusTask.RemainingWorkMilliseconds, proxyContext);
			break;
		case "RemainingWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusTask.RemainingWorkTimeSpan, proxyContext);
			break;
		case "Resume":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Resume", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, statusTask.Resume, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, statusTask.Start, proxyContext);
			break;
		case "StatusManager":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StatusManager", proxyContext);
			flag = true;
			WriteQueryResult(writer, statusTask.StatusManager, field.ObjectQuery, proxyContext);
			break;
		case "Work":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Work", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusTask.Work, proxyContext);
			break;
		case "WorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, statusTask.WorkMilliseconds, proxyContext);
			break;
		case "WorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, statusTask.WorkTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is StatusTask statusTask)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualWork", proxyContext);
			writer.WriteName("ActualWork");
			proxyContext.BeginPerformanceMarker("ActualWork");
			DataConverter.WriteString(writer, statusTask.ActualWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWork");
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			writer.WriteName("ActualWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualWorkMilliseconds");
			DataConverter.WriteInt32(writer, statusTask.ActualWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkMilliseconds");
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			writer.WriteName("ActualWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusTask.ActualWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkTimeSpan");
			CheckBlockedGetProperty("Deadline", proxyContext);
			writer.WriteName("Deadline");
			proxyContext.BeginPerformanceMarker("Deadline");
			DataConverter.WriteDateTime(writer, statusTask.Deadline, proxyContext);
			proxyContext.EndPerformanceMarker("Deadline");
			CheckBlockedGetProperty("Duration", proxyContext);
			writer.WriteName("Duration");
			proxyContext.BeginPerformanceMarker("Duration");
			DataConverter.WriteString(writer, statusTask.Duration, proxyContext);
			proxyContext.EndPerformanceMarker("Duration");
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			writer.WriteName("DurationMilliseconds");
			proxyContext.BeginPerformanceMarker("DurationMilliseconds");
			DataConverter.WriteInt32(writer, statusTask.DurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("DurationMilliseconds");
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			writer.WriteName("DurationTimeSpan");
			proxyContext.BeginPerformanceMarker("DurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusTask.DurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("DurationTimeSpan");
			CheckBlockedGetProperty("Finish", proxyContext);
			writer.WriteName("Finish");
			proxyContext.BeginPerformanceMarker("Finish");
			DataConverter.WriteDateTime(writer, statusTask.Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Finish");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, statusTask.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, statusTask.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("Overtime", proxyContext);
			writer.WriteName("Overtime");
			proxyContext.BeginPerformanceMarker("Overtime");
			DataConverter.WriteString(writer, statusTask.Overtime, proxyContext);
			proxyContext.EndPerformanceMarker("Overtime");
			CheckBlockedGetProperty("OvertimeMilliseconds", proxyContext);
			writer.WriteName("OvertimeMilliseconds");
			proxyContext.BeginPerformanceMarker("OvertimeMilliseconds");
			DataConverter.WriteInt32(writer, statusTask.OvertimeMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeMilliseconds");
			CheckBlockedGetProperty("OvertimeTimeSpan", proxyContext);
			writer.WriteName("OvertimeTimeSpan");
			proxyContext.BeginPerformanceMarker("OvertimeTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusTask.OvertimeTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeTimeSpan");
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			writer.WriteName("PercentComplete");
			proxyContext.BeginPerformanceMarker("PercentComplete");
			DataConverter.WriteInt16(writer, statusTask.PercentComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentComplete");
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			writer.WriteName("PercentWorkComplete");
			proxyContext.BeginPerformanceMarker("PercentWorkComplete");
			DataConverter.WriteInt16(writer, statusTask.PercentWorkComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentWorkComplete");
			CheckBlockedGetProperty("PhysicalPercentComplete", proxyContext);
			writer.WriteName("PhysicalPercentComplete");
			proxyContext.BeginPerformanceMarker("PhysicalPercentComplete");
			DataConverter.WriteInt16(writer, statusTask.PhysicalPercentComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PhysicalPercentComplete");
			CheckBlockedGetProperty("ProjectTaskId", proxyContext);
			writer.WriteName("ProjectTaskId");
			proxyContext.BeginPerformanceMarker("ProjectTaskId");
			DataConverter.WriteGuid(writer, statusTask.ProjectTaskId, proxyContext);
			proxyContext.EndPerformanceMarker("ProjectTaskId");
			CheckBlockedGetProperty("RegularWork", proxyContext);
			writer.WriteName("RegularWork");
			proxyContext.BeginPerformanceMarker("RegularWork");
			DataConverter.WriteString(writer, statusTask.RegularWork, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWork");
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			writer.WriteName("RegularWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RegularWorkMilliseconds");
			DataConverter.WriteInt32(writer, statusTask.RegularWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkMilliseconds");
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			writer.WriteName("RegularWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RegularWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusTask.RegularWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkTimeSpan");
			CheckBlockedGetProperty("RemainingDuration", proxyContext);
			writer.WriteName("RemainingDuration");
			proxyContext.BeginPerformanceMarker("RemainingDuration");
			DataConverter.WriteString(writer, statusTask.RemainingDuration, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingDuration");
			CheckBlockedGetProperty("RemainingDurationMilliseconds", proxyContext);
			writer.WriteName("RemainingDurationMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingDurationMilliseconds");
			DataConverter.WriteInt32(writer, statusTask.RemainingDurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingDurationMilliseconds");
			CheckBlockedGetProperty("RemainingDurationTimeSpan", proxyContext);
			writer.WriteName("RemainingDurationTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingDurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusTask.RemainingDurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingDurationTimeSpan");
			CheckBlockedGetProperty("RemainingOvertime", proxyContext);
			writer.WriteName("RemainingOvertime");
			proxyContext.BeginPerformanceMarker("RemainingOvertime");
			DataConverter.WriteString(writer, statusTask.RemainingOvertime, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertime");
			CheckBlockedGetProperty("RemainingOvertimeMilliseconds", proxyContext);
			writer.WriteName("RemainingOvertimeMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeMilliseconds");
			DataConverter.WriteInt32(writer, statusTask.RemainingOvertimeMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeMilliseconds");
			CheckBlockedGetProperty("RemainingOvertimeTimeSpan", proxyContext);
			writer.WriteName("RemainingOvertimeTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusTask.RemainingOvertimeTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeTimeSpan");
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			writer.WriteName("RemainingWork");
			proxyContext.BeginPerformanceMarker("RemainingWork");
			DataConverter.WriteString(writer, statusTask.RemainingWork, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWork");
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			writer.WriteName("RemainingWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingWorkMilliseconds");
			DataConverter.WriteInt32(writer, statusTask.RemainingWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkMilliseconds");
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			writer.WriteName("RemainingWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusTask.RemainingWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkTimeSpan");
			CheckBlockedGetProperty("Resume", proxyContext);
			writer.WriteName("Resume");
			proxyContext.BeginPerformanceMarker("Resume");
			DataConverter.WriteDateTime(writer, statusTask.Resume, proxyContext);
			proxyContext.EndPerformanceMarker("Resume");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, statusTask.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
			CheckBlockedGetProperty("Work", proxyContext);
			writer.WriteName("Work");
			proxyContext.BeginPerformanceMarker("Work");
			DataConverter.WriteString(writer, statusTask.Work, proxyContext);
			proxyContext.EndPerformanceMarker("Work");
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			writer.WriteName("WorkMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkMilliseconds");
			DataConverter.WriteInt32(writer, statusTask.WorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkMilliseconds");
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			writer.WriteName("WorkTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, statusTask.WorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("WorkTimeSpan");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is StatusTask statusTask))
		{
			return null;
		}
		return "317c3d78-86df-47ec-a284-c2272a90027c:" + statusTask.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is StatusTask statusTask))
		{
			return null;
		}
		return statusTask.UrlPath;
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
		if (!(target is StatusTask statusTask))
		{
			return null;
		}
		return statusTask.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is StatusTask statusTask))
		{
			return null;
		}
		return statusTask.GetCustomFieldValue(fieldName);
	}

	private static object GetFieldValue_MethodProxy(StatusTask target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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
		if (!(target is StatusTask target2))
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

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StatusTask statusTask))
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
		case "ActualWork":
			CheckBlockedSetProperty("ActualWork", proxyContext);
			statusTask.ActualWork = node.ConvertTo<string>();
			break;
		case "ActualWorkMilliseconds":
			CheckBlockedSetProperty("ActualWorkMilliseconds", proxyContext);
			statusTask.ActualWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "ActualWorkTimeSpan":
			CheckBlockedSetProperty("ActualWorkTimeSpan", proxyContext);
			statusTask.ActualWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Deadline":
			CheckBlockedSetProperty("Deadline", proxyContext);
			statusTask.Deadline = node.ConvertTo<DateTime>();
			break;
		case "Duration":
			CheckBlockedSetProperty("Duration", proxyContext);
			statusTask.Duration = node.ConvertTo<string>();
			break;
		case "DurationMilliseconds":
			CheckBlockedSetProperty("DurationMilliseconds", proxyContext);
			statusTask.DurationMilliseconds = node.ConvertTo<int>();
			break;
		case "DurationTimeSpan":
			CheckBlockedSetProperty("DurationTimeSpan", proxyContext);
			statusTask.DurationTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Finish":
			CheckBlockedSetProperty("Finish", proxyContext);
			statusTask.Finish = node.ConvertTo<DateTime>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			statusTask.Name = node.ConvertTo<string>();
			break;
		case "Overtime":
			CheckBlockedSetProperty("Overtime", proxyContext);
			statusTask.Overtime = node.ConvertTo<string>();
			break;
		case "OvertimeMilliseconds":
			CheckBlockedSetProperty("OvertimeMilliseconds", proxyContext);
			statusTask.OvertimeMilliseconds = node.ConvertTo<int>();
			break;
		case "OvertimeTimeSpan":
			CheckBlockedSetProperty("OvertimeTimeSpan", proxyContext);
			statusTask.OvertimeTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "PercentComplete":
			CheckBlockedSetProperty("PercentComplete", proxyContext);
			statusTask.PercentComplete = node.ConvertTo<short>();
			break;
		case "PercentWorkComplete":
			CheckBlockedSetProperty("PercentWorkComplete", proxyContext);
			statusTask.PercentWorkComplete = node.ConvertTo<short>();
			break;
		case "PhysicalPercentComplete":
			CheckBlockedSetProperty("PhysicalPercentComplete", proxyContext);
			statusTask.PhysicalPercentComplete = node.ConvertTo<short>();
			break;
		case "RegularWork":
			CheckBlockedSetProperty("RegularWork", proxyContext);
			statusTask.RegularWork = node.ConvertTo<string>();
			break;
		case "RegularWorkMilliseconds":
			CheckBlockedSetProperty("RegularWorkMilliseconds", proxyContext);
			statusTask.RegularWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "RegularWorkTimeSpan":
			CheckBlockedSetProperty("RegularWorkTimeSpan", proxyContext);
			statusTask.RegularWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "RemainingDuration":
			CheckBlockedSetProperty("RemainingDuration", proxyContext);
			statusTask.RemainingDuration = node.ConvertTo<string>();
			break;
		case "RemainingDurationMilliseconds":
			CheckBlockedSetProperty("RemainingDurationMilliseconds", proxyContext);
			statusTask.RemainingDurationMilliseconds = node.ConvertTo<int>();
			break;
		case "RemainingDurationTimeSpan":
			CheckBlockedSetProperty("RemainingDurationTimeSpan", proxyContext);
			statusTask.RemainingDurationTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "RemainingOvertime":
			CheckBlockedSetProperty("RemainingOvertime", proxyContext);
			statusTask.RemainingOvertime = node.ConvertTo<string>();
			break;
		case "RemainingOvertimeMilliseconds":
			CheckBlockedSetProperty("RemainingOvertimeMilliseconds", proxyContext);
			statusTask.RemainingOvertimeMilliseconds = node.ConvertTo<int>();
			break;
		case "RemainingOvertimeTimeSpan":
			CheckBlockedSetProperty("RemainingOvertimeTimeSpan", proxyContext);
			statusTask.RemainingOvertimeTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "RemainingWork":
			CheckBlockedSetProperty("RemainingWork", proxyContext);
			statusTask.RemainingWork = node.ConvertTo<string>();
			break;
		case "RemainingWorkMilliseconds":
			CheckBlockedSetProperty("RemainingWorkMilliseconds", proxyContext);
			statusTask.RemainingWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "RemainingWorkTimeSpan":
			CheckBlockedSetProperty("RemainingWorkTimeSpan", proxyContext);
			statusTask.RemainingWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Resume":
			CheckBlockedSetProperty("Resume", proxyContext);
			statusTask.Resume = node.ConvertTo<DateTime>();
			break;
		case "Start":
			CheckBlockedSetProperty("Start", proxyContext);
			statusTask.Start = node.ConvertTo<DateTime>();
			break;
		case "Work":
			CheckBlockedSetProperty("Work", proxyContext);
			statusTask.Work = node.ConvertTo<string>();
			break;
		case "WorkMilliseconds":
			CheckBlockedSetProperty("WorkMilliseconds", proxyContext);
			statusTask.WorkMilliseconds = node.ConvertTo<int>();
			break;
		case "WorkTimeSpan":
			CheckBlockedSetProperty("WorkTimeSpan", proxyContext);
			statusTask.WorkTimeSpan = node.ConvertTo<TimeSpan>();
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
			Name = "PercentWorkComplete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "PercentWorkComplete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PhysicalPercentComplete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "PhysicalPercentComplete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectTaskId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ProjectTaskId",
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
			Name = "Resume",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Resume",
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
