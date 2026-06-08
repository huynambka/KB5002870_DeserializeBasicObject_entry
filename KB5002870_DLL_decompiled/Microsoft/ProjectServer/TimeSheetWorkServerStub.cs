using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(TimeSheetWork), TargetTypeId = "{62b130e5-37af-4e26-854c-bb2feb846795}")]
internal class TimeSheetWorkServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[19]
	{
		"ActualWork", "ActualWorkMilliseconds", "ActualWorkTimeSpan", "Comment", "End", "Id", "NonBillableOvertimeWork", "NonBillableOvertimeWorkMilliseconds", "NonBillableOvertimeWorkTimeSpan", "NonBillableWork",
		"NonBillableWorkMilliseconds", "NonBillableWorkTimeSpan", "OvertimeWork", "OvertimeWorkMilliseconds", "OvertimeWorkTimeSpan", "PlannedWork", "PlannedWorkMilliseconds", "PlannedWorkTimeSpan", "Start"
	};

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{62b130e5-37af-4e26-854c-bb2feb846795}");

	protected override Type TargetType => typeof(TimeSheetWork);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.TimeSheetWork";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(TimeSheetWork target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(TimeSheetWork target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TimeSheetWork target2))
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
		if (!(target is TimeSheetWork timeSheetWork))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualWork":
			CheckBlockedGetProperty("ActualWork", proxyContext);
			return timeSheetWork.ActualWork;
		case "ActualWorkMilliseconds":
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			return timeSheetWork.ActualWorkMilliseconds;
		case "ActualWorkTimeSpan":
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			return timeSheetWork.ActualWorkTimeSpan;
		case "Comment":
			CheckBlockedGetProperty("Comment", proxyContext);
			return timeSheetWork.Comment;
		case "End":
			CheckBlockedGetProperty("End", proxyContext);
			return timeSheetWork.End;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return timeSheetWork.Id;
		case "NonBillableOvertimeWork":
			CheckBlockedGetProperty("NonBillableOvertimeWork", proxyContext);
			return timeSheetWork.NonBillableOvertimeWork;
		case "NonBillableOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("NonBillableOvertimeWorkMilliseconds", proxyContext);
			return timeSheetWork.NonBillableOvertimeWorkMilliseconds;
		case "NonBillableOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("NonBillableOvertimeWorkTimeSpan", proxyContext);
			return timeSheetWork.NonBillableOvertimeWorkTimeSpan;
		case "NonBillableWork":
			CheckBlockedGetProperty("NonBillableWork", proxyContext);
			return timeSheetWork.NonBillableWork;
		case "NonBillableWorkMilliseconds":
			CheckBlockedGetProperty("NonBillableWorkMilliseconds", proxyContext);
			return timeSheetWork.NonBillableWorkMilliseconds;
		case "NonBillableWorkTimeSpan":
			CheckBlockedGetProperty("NonBillableWorkTimeSpan", proxyContext);
			return timeSheetWork.NonBillableWorkTimeSpan;
		case "OvertimeWork":
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			return timeSheetWork.OvertimeWork;
		case "OvertimeWorkMilliseconds":
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			return timeSheetWork.OvertimeWorkMilliseconds;
		case "OvertimeWorkTimeSpan":
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			return timeSheetWork.OvertimeWorkTimeSpan;
		case "PlannedWork":
			CheckBlockedGetProperty("PlannedWork", proxyContext);
			return timeSheetWork.PlannedWork;
		case "PlannedWorkMilliseconds":
			CheckBlockedGetProperty("PlannedWorkMilliseconds", proxyContext);
			return timeSheetWork.PlannedWorkMilliseconds;
		case "PlannedWorkTimeSpan":
			CheckBlockedGetProperty("PlannedWorkTimeSpan", proxyContext);
			return timeSheetWork.PlannedWorkTimeSpan;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return timeSheetWork.Start;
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
		if (!(target is TimeSheetWork timeSheetWork))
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
			timeSheetWork.ActualWork = DataConverter.ToString(node, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			CheckBlockedSetProperty("ActualWorkMilliseconds", proxyContext);
			timeSheetWork.ActualWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			CheckBlockedSetProperty("ActualWorkTimeSpan", proxyContext);
			timeSheetWork.ActualWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Comment":
			CheckBlockedSetProperty("Comment", proxyContext);
			timeSheetWork.Comment = DataConverter.ToString(node, proxyContext);
			break;
		case "End":
			CheckBlockedSetProperty("End", proxyContext);
			timeSheetWork.End = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "NonBillableOvertimeWork":
			CheckBlockedSetProperty("NonBillableOvertimeWork", proxyContext);
			timeSheetWork.NonBillableOvertimeWork = DataConverter.ToString(node, proxyContext);
			break;
		case "NonBillableOvertimeWorkMilliseconds":
			CheckBlockedSetProperty("NonBillableOvertimeWorkMilliseconds", proxyContext);
			timeSheetWork.NonBillableOvertimeWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "NonBillableOvertimeWorkTimeSpan":
			CheckBlockedSetProperty("NonBillableOvertimeWorkTimeSpan", proxyContext);
			timeSheetWork.NonBillableOvertimeWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "NonBillableWork":
			CheckBlockedSetProperty("NonBillableWork", proxyContext);
			timeSheetWork.NonBillableWork = DataConverter.ToString(node, proxyContext);
			break;
		case "NonBillableWorkMilliseconds":
			CheckBlockedSetProperty("NonBillableWorkMilliseconds", proxyContext);
			timeSheetWork.NonBillableWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "NonBillableWorkTimeSpan":
			CheckBlockedSetProperty("NonBillableWorkTimeSpan", proxyContext);
			timeSheetWork.NonBillableWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "OvertimeWork":
			CheckBlockedSetProperty("OvertimeWork", proxyContext);
			timeSheetWork.OvertimeWork = DataConverter.ToString(node, proxyContext);
			break;
		case "OvertimeWorkMilliseconds":
			CheckBlockedSetProperty("OvertimeWorkMilliseconds", proxyContext);
			timeSheetWork.OvertimeWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "OvertimeWorkTimeSpan":
			CheckBlockedSetProperty("OvertimeWorkTimeSpan", proxyContext);
			timeSheetWork.OvertimeWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "PlannedWork":
			CheckBlockedSetProperty("PlannedWork", proxyContext);
			timeSheetWork.PlannedWork = DataConverter.ToString(node, proxyContext);
			break;
		case "PlannedWorkMilliseconds":
			CheckBlockedSetProperty("PlannedWorkMilliseconds", proxyContext);
			timeSheetWork.PlannedWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "PlannedWorkTimeSpan":
			CheckBlockedSetProperty("PlannedWorkTimeSpan", proxyContext);
			timeSheetWork.PlannedWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Start":
			CheckBlockedSetProperty("Start", proxyContext);
			timeSheetWork.Start = DataConverter.ToDateTime(node, proxyContext);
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
		if (!(target is TimeSheetWork timeSheetWork))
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
			DataConverter.WriteString(writer, timeSheetWork.ActualWork, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheetWork.ActualWorkMilliseconds, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheetWork.ActualWorkTimeSpan, proxyContext);
			break;
		case "Comment":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Comment", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheetWork.Comment, proxyContext);
			break;
		case "End":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("End", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, timeSheetWork.End, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, timeSheetWork.Id, proxyContext);
			break;
		case "NonBillableOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NonBillableOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheetWork.NonBillableOvertimeWork, proxyContext);
			break;
		case "NonBillableOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NonBillableOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheetWork.NonBillableOvertimeWorkMilliseconds, proxyContext);
			break;
		case "NonBillableOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NonBillableOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheetWork.NonBillableOvertimeWorkTimeSpan, proxyContext);
			break;
		case "NonBillableWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NonBillableWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheetWork.NonBillableWork, proxyContext);
			break;
		case "NonBillableWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NonBillableWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheetWork.NonBillableWorkMilliseconds, proxyContext);
			break;
		case "NonBillableWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NonBillableWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheetWork.NonBillableWorkTimeSpan, proxyContext);
			break;
		case "OvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheetWork.OvertimeWork, proxyContext);
			break;
		case "OvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheetWork.OvertimeWorkMilliseconds, proxyContext);
			break;
		case "OvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheetWork.OvertimeWorkTimeSpan, proxyContext);
			break;
		case "PlannedWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PlannedWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheetWork.PlannedWork, proxyContext);
			break;
		case "PlannedWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PlannedWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheetWork.PlannedWorkMilliseconds, proxyContext);
			break;
		case "PlannedWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PlannedWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheetWork.PlannedWorkTimeSpan, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, timeSheetWork.Start, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is TimeSheetWork timeSheetWork)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualWork", proxyContext);
			writer.WriteName("ActualWork");
			proxyContext.BeginPerformanceMarker("ActualWork");
			DataConverter.WriteString(writer, timeSheetWork.ActualWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWork");
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			writer.WriteName("ActualWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheetWork.ActualWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkMilliseconds");
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			writer.WriteName("ActualWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheetWork.ActualWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkTimeSpan");
			CheckBlockedGetProperty("Comment", proxyContext);
			writer.WriteName("Comment");
			proxyContext.BeginPerformanceMarker("Comment");
			DataConverter.WriteString(writer, timeSheetWork.Comment, proxyContext);
			proxyContext.EndPerformanceMarker("Comment");
			CheckBlockedGetProperty("End", proxyContext);
			writer.WriteName("End");
			proxyContext.BeginPerformanceMarker("End");
			DataConverter.WriteDateTime(writer, timeSheetWork.End, proxyContext);
			proxyContext.EndPerformanceMarker("End");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, timeSheetWork.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("NonBillableOvertimeWork", proxyContext);
			writer.WriteName("NonBillableOvertimeWork");
			proxyContext.BeginPerformanceMarker("NonBillableOvertimeWork");
			DataConverter.WriteString(writer, timeSheetWork.NonBillableOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("NonBillableOvertimeWork");
			CheckBlockedGetProperty("NonBillableOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("NonBillableOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("NonBillableOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheetWork.NonBillableOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("NonBillableOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("NonBillableOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("NonBillableOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("NonBillableOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheetWork.NonBillableOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("NonBillableOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("NonBillableWork", proxyContext);
			writer.WriteName("NonBillableWork");
			proxyContext.BeginPerformanceMarker("NonBillableWork");
			DataConverter.WriteString(writer, timeSheetWork.NonBillableWork, proxyContext);
			proxyContext.EndPerformanceMarker("NonBillableWork");
			CheckBlockedGetProperty("NonBillableWorkMilliseconds", proxyContext);
			writer.WriteName("NonBillableWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("NonBillableWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheetWork.NonBillableWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("NonBillableWorkMilliseconds");
			CheckBlockedGetProperty("NonBillableWorkTimeSpan", proxyContext);
			writer.WriteName("NonBillableWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("NonBillableWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheetWork.NonBillableWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("NonBillableWorkTimeSpan");
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			writer.WriteName("OvertimeWork");
			proxyContext.BeginPerformanceMarker("OvertimeWork");
			DataConverter.WriteString(writer, timeSheetWork.OvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWork");
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("OvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("OvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheetWork.OvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWorkMilliseconds");
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("OvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("OvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheetWork.OvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWorkTimeSpan");
			CheckBlockedGetProperty("PlannedWork", proxyContext);
			writer.WriteName("PlannedWork");
			proxyContext.BeginPerformanceMarker("PlannedWork");
			DataConverter.WriteString(writer, timeSheetWork.PlannedWork, proxyContext);
			proxyContext.EndPerformanceMarker("PlannedWork");
			CheckBlockedGetProperty("PlannedWorkMilliseconds", proxyContext);
			writer.WriteName("PlannedWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("PlannedWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheetWork.PlannedWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("PlannedWorkMilliseconds");
			CheckBlockedGetProperty("PlannedWorkTimeSpan", proxyContext);
			writer.WriteName("PlannedWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("PlannedWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheetWork.PlannedWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("PlannedWorkTimeSpan");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, timeSheetWork.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is TimeSheetWork timeSheetWork))
		{
			return null;
		}
		return "4b5c443b-782e-4385-9001-4a851e39adc4:" + timeSheetWork.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is TimeSheetWork timeSheetWork))
		{
			return null;
		}
		return timeSheetWork.UrlPath;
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

	private static void Update_MethodProxy(TimeSheetWork target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(TimeSheetWork target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TimeSheetWork target2))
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
		if (!(target is TimeSheetWork timeSheetWork))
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
			timeSheetWork.ActualWork = node.ConvertTo<string>();
			break;
		case "ActualWorkMilliseconds":
			CheckBlockedSetProperty("ActualWorkMilliseconds", proxyContext);
			timeSheetWork.ActualWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "ActualWorkTimeSpan":
			CheckBlockedSetProperty("ActualWorkTimeSpan", proxyContext);
			timeSheetWork.ActualWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Comment":
			CheckBlockedSetProperty("Comment", proxyContext);
			timeSheetWork.Comment = node.ConvertTo<string>();
			break;
		case "End":
			CheckBlockedSetProperty("End", proxyContext);
			timeSheetWork.End = node.ConvertTo<DateTime>();
			break;
		case "NonBillableOvertimeWork":
			CheckBlockedSetProperty("NonBillableOvertimeWork", proxyContext);
			timeSheetWork.NonBillableOvertimeWork = node.ConvertTo<string>();
			break;
		case "NonBillableOvertimeWorkMilliseconds":
			CheckBlockedSetProperty("NonBillableOvertimeWorkMilliseconds", proxyContext);
			timeSheetWork.NonBillableOvertimeWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "NonBillableOvertimeWorkTimeSpan":
			CheckBlockedSetProperty("NonBillableOvertimeWorkTimeSpan", proxyContext);
			timeSheetWork.NonBillableOvertimeWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "NonBillableWork":
			CheckBlockedSetProperty("NonBillableWork", proxyContext);
			timeSheetWork.NonBillableWork = node.ConvertTo<string>();
			break;
		case "NonBillableWorkMilliseconds":
			CheckBlockedSetProperty("NonBillableWorkMilliseconds", proxyContext);
			timeSheetWork.NonBillableWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "NonBillableWorkTimeSpan":
			CheckBlockedSetProperty("NonBillableWorkTimeSpan", proxyContext);
			timeSheetWork.NonBillableWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "OvertimeWork":
			CheckBlockedSetProperty("OvertimeWork", proxyContext);
			timeSheetWork.OvertimeWork = node.ConvertTo<string>();
			break;
		case "OvertimeWorkMilliseconds":
			CheckBlockedSetProperty("OvertimeWorkMilliseconds", proxyContext);
			timeSheetWork.OvertimeWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "OvertimeWorkTimeSpan":
			CheckBlockedSetProperty("OvertimeWorkTimeSpan", proxyContext);
			timeSheetWork.OvertimeWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "PlannedWork":
			CheckBlockedSetProperty("PlannedWork", proxyContext);
			timeSheetWork.PlannedWork = node.ConvertTo<string>();
			break;
		case "PlannedWorkMilliseconds":
			CheckBlockedSetProperty("PlannedWorkMilliseconds", proxyContext);
			timeSheetWork.PlannedWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "PlannedWorkTimeSpan":
			CheckBlockedSetProperty("PlannedWorkTimeSpan", proxyContext);
			timeSheetWork.PlannedWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Start":
			CheckBlockedSetProperty("Start", proxyContext);
			timeSheetWork.Start = node.ConvertTo<DateTime>();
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
			Name = "End",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "End",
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
			Name = "NonBillableOvertimeWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NonBillableOvertimeWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NonBillableOvertimeWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "NonBillableOvertimeWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NonBillableOvertimeWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "NonBillableOvertimeWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NonBillableWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NonBillableWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NonBillableWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "NonBillableWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NonBillableWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "NonBillableWorkTimeSpan",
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
			Name = "PlannedWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PlannedWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PlannedWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "PlannedWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PlannedWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "PlannedWorkTimeSpan",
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
	}
}
