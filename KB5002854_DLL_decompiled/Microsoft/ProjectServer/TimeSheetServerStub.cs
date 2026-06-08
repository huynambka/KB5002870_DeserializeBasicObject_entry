using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(TimeSheet), TargetTypeId = "{172753f4-e546-48c5-acca-aa13d3b28c63}")]
internal class TimeSheetServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[23]
	{
		"Comments", "EntryMode", "Id", "IsControlledByOwner", "IsProcessed", "Name", "Status", "TotalActualWork", "TotalActualWorkMilliseconds", "TotalActualWorkTimeSpan",
		"TotalNonBillableOvertimeWork", "TotalNonBillableOvertimeWorkMilliseconds", "TotalNonBillableOvertimeWorkTimeSpan", "TotalNonBillableWork", "TotalNonBillableWorkMilliseconds", "TotalNonBillableWorkTimeSpan", "TotalOvertimeWork", "TotalOvertimeWorkMilliseconds", "TotalOvertimeWorkTimeSpan", "TotalWork",
		"TotalWorkMilliseconds", "TotalWorkTimeSpan", "WeekStartsOn"
	};

	private static string[] s_refProperties = new string[4] { "Creator", "Lines", "Manager", "Period" };

	private static Guid s_targetTypeId = new Guid("{172753f4-e546-48c5-acca-aa13d3b28c63}");

	protected override Type TargetType => typeof(TimeSheet);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.TimeSheet";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(TimeSheet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(TimeSheet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static void Submit_MethodProxy(TimeSheet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string comment = DataConverter.ToString(argument, proxyContext);
		target.Submit(comment);
	}

	private static void Recall_MethodProxy(TimeSheet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Recall();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TimeSheet target2))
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
		case "Recall":
			isVoid = true;
			CheckBlockedMethod("Recall", proxyContext);
			Recall_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is TimeSheet timeSheet))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Comments":
			CheckBlockedGetProperty("Comments", proxyContext);
			return timeSheet.Comments;
		case "Creator":
			CheckBlockedGetProperty("Creator", proxyContext);
			return timeSheet.Creator;
		case "EntryMode":
			CheckBlockedGetProperty("EntryMode", proxyContext);
			return timeSheet.EntryMode;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return timeSheet.Id;
		case "IsControlledByOwner":
			CheckBlockedGetProperty("IsControlledByOwner", proxyContext);
			return timeSheet.IsControlledByOwner;
		case "IsProcessed":
			CheckBlockedGetProperty("IsProcessed", proxyContext);
			return timeSheet.IsProcessed;
		case "Lines":
			CheckBlockedGetProperty("Lines", proxyContext);
			return timeSheet.Lines;
		case "Manager":
			CheckBlockedGetProperty("Manager", proxyContext);
			return timeSheet.Manager;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return timeSheet.Name;
		case "Period":
			CheckBlockedGetProperty("Period", proxyContext);
			return timeSheet.Period;
		case "Status":
			CheckBlockedGetProperty("Status", proxyContext);
			return timeSheet.Status;
		case "TotalActualWork":
			CheckBlockedGetProperty("TotalActualWork", proxyContext);
			return timeSheet.TotalActualWork;
		case "TotalActualWorkMilliseconds":
			CheckBlockedGetProperty("TotalActualWorkMilliseconds", proxyContext);
			return timeSheet.TotalActualWorkMilliseconds;
		case "TotalActualWorkTimeSpan":
			CheckBlockedGetProperty("TotalActualWorkTimeSpan", proxyContext);
			return timeSheet.TotalActualWorkTimeSpan;
		case "TotalNonBillableOvertimeWork":
			CheckBlockedGetProperty("TotalNonBillableOvertimeWork", proxyContext);
			return timeSheet.TotalNonBillableOvertimeWork;
		case "TotalNonBillableOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("TotalNonBillableOvertimeWorkMilliseconds", proxyContext);
			return timeSheet.TotalNonBillableOvertimeWorkMilliseconds;
		case "TotalNonBillableOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("TotalNonBillableOvertimeWorkTimeSpan", proxyContext);
			return timeSheet.TotalNonBillableOvertimeWorkTimeSpan;
		case "TotalNonBillableWork":
			CheckBlockedGetProperty("TotalNonBillableWork", proxyContext);
			return timeSheet.TotalNonBillableWork;
		case "TotalNonBillableWorkMilliseconds":
			CheckBlockedGetProperty("TotalNonBillableWorkMilliseconds", proxyContext);
			return timeSheet.TotalNonBillableWorkMilliseconds;
		case "TotalNonBillableWorkTimeSpan":
			CheckBlockedGetProperty("TotalNonBillableWorkTimeSpan", proxyContext);
			return timeSheet.TotalNonBillableWorkTimeSpan;
		case "TotalOvertimeWork":
			CheckBlockedGetProperty("TotalOvertimeWork", proxyContext);
			return timeSheet.TotalOvertimeWork;
		case "TotalOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("TotalOvertimeWorkMilliseconds", proxyContext);
			return timeSheet.TotalOvertimeWorkMilliseconds;
		case "TotalOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("TotalOvertimeWorkTimeSpan", proxyContext);
			return timeSheet.TotalOvertimeWorkTimeSpan;
		case "TotalWork":
			CheckBlockedGetProperty("TotalWork", proxyContext);
			return timeSheet.TotalWork;
		case "TotalWorkMilliseconds":
			CheckBlockedGetProperty("TotalWorkMilliseconds", proxyContext);
			return timeSheet.TotalWorkMilliseconds;
		case "TotalWorkTimeSpan":
			CheckBlockedGetProperty("TotalWorkTimeSpan", proxyContext);
			return timeSheet.TotalWorkTimeSpan;
		case "WeekStartsOn":
			CheckBlockedGetProperty("WeekStartsOn", proxyContext);
			return timeSheet.WeekStartsOn;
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
		if (!(target is TimeSheet timeSheet))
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
		case "EntryMode":
			CheckBlockedSetProperty("EntryMode", proxyContext);
			timeSheet.EntryMode = DataConverter.ToEnum<TimeSheetEntryMode>(node, proxyContext);
			break;
		case "IsControlledByOwner":
			CheckBlockedSetProperty("IsControlledByOwner", proxyContext);
			timeSheet.IsControlledByOwner = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsProcessed":
			CheckBlockedSetProperty("IsProcessed", proxyContext);
			timeSheet.IsProcessed = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			timeSheet.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "Status":
			CheckBlockedSetProperty("Status", proxyContext);
			timeSheet.Status = DataConverter.ToEnum<TimeSheetStatus>(node, proxyContext);
			break;
		case "TotalActualWork":
			CheckBlockedSetProperty("TotalActualWork", proxyContext);
			timeSheet.TotalActualWork = DataConverter.ToString(node, proxyContext);
			break;
		case "TotalActualWorkMilliseconds":
			CheckBlockedSetProperty("TotalActualWorkMilliseconds", proxyContext);
			timeSheet.TotalActualWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "TotalActualWorkTimeSpan":
			CheckBlockedSetProperty("TotalActualWorkTimeSpan", proxyContext);
			timeSheet.TotalActualWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "TotalNonBillableOvertimeWork":
			CheckBlockedSetProperty("TotalNonBillableOvertimeWork", proxyContext);
			timeSheet.TotalNonBillableOvertimeWork = DataConverter.ToString(node, proxyContext);
			break;
		case "TotalNonBillableOvertimeWorkMilliseconds":
			CheckBlockedSetProperty("TotalNonBillableOvertimeWorkMilliseconds", proxyContext);
			timeSheet.TotalNonBillableOvertimeWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "TotalNonBillableOvertimeWorkTimeSpan":
			CheckBlockedSetProperty("TotalNonBillableOvertimeWorkTimeSpan", proxyContext);
			timeSheet.TotalNonBillableOvertimeWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "TotalNonBillableWork":
			CheckBlockedSetProperty("TotalNonBillableWork", proxyContext);
			timeSheet.TotalNonBillableWork = DataConverter.ToString(node, proxyContext);
			break;
		case "TotalNonBillableWorkMilliseconds":
			CheckBlockedSetProperty("TotalNonBillableWorkMilliseconds", proxyContext);
			timeSheet.TotalNonBillableWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "TotalNonBillableWorkTimeSpan":
			CheckBlockedSetProperty("TotalNonBillableWorkTimeSpan", proxyContext);
			timeSheet.TotalNonBillableWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "TotalOvertimeWork":
			CheckBlockedSetProperty("TotalOvertimeWork", proxyContext);
			timeSheet.TotalOvertimeWork = DataConverter.ToString(node, proxyContext);
			break;
		case "TotalOvertimeWorkMilliseconds":
			CheckBlockedSetProperty("TotalOvertimeWorkMilliseconds", proxyContext);
			timeSheet.TotalOvertimeWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "TotalOvertimeWorkTimeSpan":
			CheckBlockedSetProperty("TotalOvertimeWorkTimeSpan", proxyContext);
			timeSheet.TotalOvertimeWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "TotalWork":
			CheckBlockedSetProperty("TotalWork", proxyContext);
			timeSheet.TotalWork = DataConverter.ToString(node, proxyContext);
			break;
		case "TotalWorkMilliseconds":
			CheckBlockedSetProperty("TotalWorkMilliseconds", proxyContext);
			timeSheet.TotalWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "TotalWorkTimeSpan":
			CheckBlockedSetProperty("TotalWorkTimeSpan", proxyContext);
			timeSheet.TotalWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "WeekStartsOn":
			CheckBlockedSetProperty("WeekStartsOn", proxyContext);
			timeSheet.WeekStartsOn = DataConverter.ToByte(node, proxyContext);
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
		if (!(target is TimeSheet timeSheet))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Comments":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Comments", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheet.Comments, proxyContext);
			break;
		case "Creator":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Creator", proxyContext);
			flag = true;
			WriteQueryResult(writer, timeSheet.Creator, field.ObjectQuery, proxyContext);
			break;
		case "EntryMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EntryMode", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, timeSheet.EntryMode, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, timeSheet.Id, proxyContext);
			break;
		case "IsControlledByOwner":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsControlledByOwner", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, timeSheet.IsControlledByOwner, proxyContext);
			break;
		case "IsProcessed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsProcessed", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, timeSheet.IsProcessed, proxyContext);
			break;
		case "Lines":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Lines", proxyContext);
			flag = true;
			WriteQueryResult(writer, timeSheet.Lines, field.ObjectQuery, proxyContext);
			break;
		case "Manager":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Manager", proxyContext);
			flag = true;
			WriteQueryResult(writer, timeSheet.Manager, field.ObjectQuery, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheet.Name, proxyContext);
			break;
		case "Period":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Period", proxyContext);
			flag = true;
			WriteQueryResult(writer, timeSheet.Period, field.ObjectQuery, proxyContext);
			break;
		case "Status":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Status", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, timeSheet.Status, proxyContext);
			break;
		case "TotalActualWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalActualWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheet.TotalActualWork, proxyContext);
			break;
		case "TotalActualWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalActualWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheet.TotalActualWorkMilliseconds, proxyContext);
			break;
		case "TotalActualWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalActualWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheet.TotalActualWorkTimeSpan, proxyContext);
			break;
		case "TotalNonBillableOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalNonBillableOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheet.TotalNonBillableOvertimeWork, proxyContext);
			break;
		case "TotalNonBillableOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalNonBillableOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheet.TotalNonBillableOvertimeWorkMilliseconds, proxyContext);
			break;
		case "TotalNonBillableOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalNonBillableOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheet.TotalNonBillableOvertimeWorkTimeSpan, proxyContext);
			break;
		case "TotalNonBillableWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalNonBillableWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheet.TotalNonBillableWork, proxyContext);
			break;
		case "TotalNonBillableWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalNonBillableWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheet.TotalNonBillableWorkMilliseconds, proxyContext);
			break;
		case "TotalNonBillableWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalNonBillableWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheet.TotalNonBillableWorkTimeSpan, proxyContext);
			break;
		case "TotalOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheet.TotalOvertimeWork, proxyContext);
			break;
		case "TotalOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheet.TotalOvertimeWorkMilliseconds, proxyContext);
			break;
		case "TotalOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheet.TotalOvertimeWorkTimeSpan, proxyContext);
			break;
		case "TotalWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheet.TotalWork, proxyContext);
			break;
		case "TotalWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheet.TotalWorkMilliseconds, proxyContext);
			break;
		case "TotalWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheet.TotalWorkTimeSpan, proxyContext);
			break;
		case "WeekStartsOn":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WeekStartsOn", proxyContext);
			flag = true;
			DataConverter.WriteByte(writer, timeSheet.WeekStartsOn, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is TimeSheet timeSheet)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Comments", proxyContext);
			writer.WriteName("Comments");
			proxyContext.BeginPerformanceMarker("Comments");
			DataConverter.WriteString(writer, timeSheet.Comments, proxyContext);
			proxyContext.EndPerformanceMarker("Comments");
			CheckBlockedGetProperty("EntryMode", proxyContext);
			writer.WriteName("EntryMode");
			proxyContext.BeginPerformanceMarker("EntryMode");
			DataConverter.WriteEnum(writer, timeSheet.EntryMode, proxyContext);
			proxyContext.EndPerformanceMarker("EntryMode");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, timeSheet.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsControlledByOwner", proxyContext);
			writer.WriteName("IsControlledByOwner");
			proxyContext.BeginPerformanceMarker("IsControlledByOwner");
			DataConverter.WriteBoolean(writer, timeSheet.IsControlledByOwner, proxyContext);
			proxyContext.EndPerformanceMarker("IsControlledByOwner");
			CheckBlockedGetProperty("IsProcessed", proxyContext);
			writer.WriteName("IsProcessed");
			proxyContext.BeginPerformanceMarker("IsProcessed");
			DataConverter.WriteBoolean(writer, timeSheet.IsProcessed, proxyContext);
			proxyContext.EndPerformanceMarker("IsProcessed");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, timeSheet.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("Status", proxyContext);
			writer.WriteName("Status");
			proxyContext.BeginPerformanceMarker("Status");
			DataConverter.WriteEnum(writer, timeSheet.Status, proxyContext);
			proxyContext.EndPerformanceMarker("Status");
			CheckBlockedGetProperty("TotalActualWork", proxyContext);
			writer.WriteName("TotalActualWork");
			proxyContext.BeginPerformanceMarker("TotalActualWork");
			DataConverter.WriteString(writer, timeSheet.TotalActualWork, proxyContext);
			proxyContext.EndPerformanceMarker("TotalActualWork");
			CheckBlockedGetProperty("TotalActualWorkMilliseconds", proxyContext);
			writer.WriteName("TotalActualWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("TotalActualWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheet.TotalActualWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("TotalActualWorkMilliseconds");
			CheckBlockedGetProperty("TotalActualWorkTimeSpan", proxyContext);
			writer.WriteName("TotalActualWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("TotalActualWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheet.TotalActualWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("TotalActualWorkTimeSpan");
			CheckBlockedGetProperty("TotalNonBillableOvertimeWork", proxyContext);
			writer.WriteName("TotalNonBillableOvertimeWork");
			proxyContext.BeginPerformanceMarker("TotalNonBillableOvertimeWork");
			DataConverter.WriteString(writer, timeSheet.TotalNonBillableOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("TotalNonBillableOvertimeWork");
			CheckBlockedGetProperty("TotalNonBillableOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("TotalNonBillableOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("TotalNonBillableOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheet.TotalNonBillableOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("TotalNonBillableOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("TotalNonBillableOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("TotalNonBillableOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("TotalNonBillableOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheet.TotalNonBillableOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("TotalNonBillableOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("TotalNonBillableWork", proxyContext);
			writer.WriteName("TotalNonBillableWork");
			proxyContext.BeginPerformanceMarker("TotalNonBillableWork");
			DataConverter.WriteString(writer, timeSheet.TotalNonBillableWork, proxyContext);
			proxyContext.EndPerformanceMarker("TotalNonBillableWork");
			CheckBlockedGetProperty("TotalNonBillableWorkMilliseconds", proxyContext);
			writer.WriteName("TotalNonBillableWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("TotalNonBillableWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheet.TotalNonBillableWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("TotalNonBillableWorkMilliseconds");
			CheckBlockedGetProperty("TotalNonBillableWorkTimeSpan", proxyContext);
			writer.WriteName("TotalNonBillableWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("TotalNonBillableWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheet.TotalNonBillableWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("TotalNonBillableWorkTimeSpan");
			CheckBlockedGetProperty("TotalOvertimeWork", proxyContext);
			writer.WriteName("TotalOvertimeWork");
			proxyContext.BeginPerformanceMarker("TotalOvertimeWork");
			DataConverter.WriteString(writer, timeSheet.TotalOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("TotalOvertimeWork");
			CheckBlockedGetProperty("TotalOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("TotalOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("TotalOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheet.TotalOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("TotalOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("TotalOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("TotalOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("TotalOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheet.TotalOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("TotalOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("TotalWork", proxyContext);
			writer.WriteName("TotalWork");
			proxyContext.BeginPerformanceMarker("TotalWork");
			DataConverter.WriteString(writer, timeSheet.TotalWork, proxyContext);
			proxyContext.EndPerformanceMarker("TotalWork");
			CheckBlockedGetProperty("TotalWorkMilliseconds", proxyContext);
			writer.WriteName("TotalWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("TotalWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheet.TotalWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("TotalWorkMilliseconds");
			CheckBlockedGetProperty("TotalWorkTimeSpan", proxyContext);
			writer.WriteName("TotalWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("TotalWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheet.TotalWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("TotalWorkTimeSpan");
			CheckBlockedGetProperty("WeekStartsOn", proxyContext);
			writer.WriteName("WeekStartsOn");
			proxyContext.BeginPerformanceMarker("WeekStartsOn");
			DataConverter.WriteByte(writer, timeSheet.WeekStartsOn, proxyContext);
			proxyContext.EndPerformanceMarker("WeekStartsOn");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is TimeSheet timeSheet))
		{
			return null;
		}
		return "ca651b43-f90b-41fc-b8b9-e8e7a5b78902:" + timeSheet.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is TimeSheet timeSheet))
		{
			return null;
		}
		return timeSheet.UrlPath;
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

	private static void Update_MethodProxy(TimeSheet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(TimeSheet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static void Submit_MethodProxy(TimeSheet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string comment = argument.ConvertTo<string>();
		target.Submit(comment);
	}

	private static void Recall_MethodProxy(TimeSheet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Recall();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TimeSheet target2))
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
		case "Recall":
			isVoid = true;
			CheckBlockedMethod("Recall", proxyContext);
			Recall_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is TimeSheet timeSheet))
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
		case "EntryMode":
			CheckBlockedSetProperty("EntryMode", proxyContext);
			timeSheet.EntryMode = node.ConvertTo<TimeSheetEntryMode>();
			break;
		case "IsControlledByOwner":
			CheckBlockedSetProperty("IsControlledByOwner", proxyContext);
			timeSheet.IsControlledByOwner = node.ConvertTo<bool>();
			break;
		case "IsProcessed":
			CheckBlockedSetProperty("IsProcessed", proxyContext);
			timeSheet.IsProcessed = node.ConvertTo<bool>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			timeSheet.Name = node.ConvertTo<string>();
			break;
		case "Status":
			CheckBlockedSetProperty("Status", proxyContext);
			timeSheet.Status = node.ConvertTo<TimeSheetStatus>();
			break;
		case "TotalActualWork":
			CheckBlockedSetProperty("TotalActualWork", proxyContext);
			timeSheet.TotalActualWork = node.ConvertTo<string>();
			break;
		case "TotalActualWorkMilliseconds":
			CheckBlockedSetProperty("TotalActualWorkMilliseconds", proxyContext);
			timeSheet.TotalActualWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "TotalActualWorkTimeSpan":
			CheckBlockedSetProperty("TotalActualWorkTimeSpan", proxyContext);
			timeSheet.TotalActualWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "TotalNonBillableOvertimeWork":
			CheckBlockedSetProperty("TotalNonBillableOvertimeWork", proxyContext);
			timeSheet.TotalNonBillableOvertimeWork = node.ConvertTo<string>();
			break;
		case "TotalNonBillableOvertimeWorkMilliseconds":
			CheckBlockedSetProperty("TotalNonBillableOvertimeWorkMilliseconds", proxyContext);
			timeSheet.TotalNonBillableOvertimeWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "TotalNonBillableOvertimeWorkTimeSpan":
			CheckBlockedSetProperty("TotalNonBillableOvertimeWorkTimeSpan", proxyContext);
			timeSheet.TotalNonBillableOvertimeWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "TotalNonBillableWork":
			CheckBlockedSetProperty("TotalNonBillableWork", proxyContext);
			timeSheet.TotalNonBillableWork = node.ConvertTo<string>();
			break;
		case "TotalNonBillableWorkMilliseconds":
			CheckBlockedSetProperty("TotalNonBillableWorkMilliseconds", proxyContext);
			timeSheet.TotalNonBillableWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "TotalNonBillableWorkTimeSpan":
			CheckBlockedSetProperty("TotalNonBillableWorkTimeSpan", proxyContext);
			timeSheet.TotalNonBillableWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "TotalOvertimeWork":
			CheckBlockedSetProperty("TotalOvertimeWork", proxyContext);
			timeSheet.TotalOvertimeWork = node.ConvertTo<string>();
			break;
		case "TotalOvertimeWorkMilliseconds":
			CheckBlockedSetProperty("TotalOvertimeWorkMilliseconds", proxyContext);
			timeSheet.TotalOvertimeWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "TotalOvertimeWorkTimeSpan":
			CheckBlockedSetProperty("TotalOvertimeWorkTimeSpan", proxyContext);
			timeSheet.TotalOvertimeWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "TotalWork":
			CheckBlockedSetProperty("TotalWork", proxyContext);
			timeSheet.TotalWork = node.ConvertTo<string>();
			break;
		case "TotalWorkMilliseconds":
			CheckBlockedSetProperty("TotalWorkMilliseconds", proxyContext);
			timeSheet.TotalWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "TotalWorkTimeSpan":
			CheckBlockedSetProperty("TotalWorkTimeSpan", proxyContext);
			timeSheet.TotalWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "WeekStartsOn":
			CheckBlockedSetProperty("WeekStartsOn", proxyContext);
			timeSheet.WeekStartsOn = node.ConvertTo<byte>();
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
			Name = "Recall",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Recall",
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
			ClientLibraryTargets = ClientLibraryTargets.All,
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
			Name = "Comments",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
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
			Name = "Creator",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Creator",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EntryMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSheetEntryMode),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = TimeSheetEntryMode.NotSpecified,
			OriginalName = "EntryMode",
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
			Name = "IsControlledByOwner",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsControlledByOwner",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsProcessed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsProcessed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Lines",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSheetLineCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Lines",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Manager",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Manager",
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
			Name = "Period",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSheetPeriod),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Period",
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
			PropertyType = typeof(TimeSheetStatus),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = TimeSheetStatus.NotSpecified,
			OriginalName = "Status",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalActualWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TotalActualWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalActualWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "TotalActualWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalActualWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "TotalActualWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalNonBillableOvertimeWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TotalNonBillableOvertimeWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalNonBillableOvertimeWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "TotalNonBillableOvertimeWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalNonBillableOvertimeWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "TotalNonBillableOvertimeWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalNonBillableWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TotalNonBillableWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalNonBillableWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "TotalNonBillableWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalNonBillableWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "TotalNonBillableWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalOvertimeWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TotalOvertimeWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalOvertimeWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "TotalOvertimeWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalOvertimeWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "TotalOvertimeWorkTimeSpan",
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			Name = "WeekStartsOn",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(byte),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (byte)0,
			OriginalName = "WeekStartsOn",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
