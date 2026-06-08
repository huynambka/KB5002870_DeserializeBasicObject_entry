using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(Assignment), TargetTypeId = "{aaced30f-e1e9-484f-b262-ae4e62b3359a}")]
internal class AssignmentServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[44]
	{
		"ActualCostWorkPerformed", "ActualOvertimeCost", "BaselineCost", "BaselineCostPerUse", "BaselineFinish", "BaselineStart", "BaselineWork", "BaselineWorkMilliseconds", "BaselineWorkTimeSpan", "BudgetedCostWorkPerformed",
		"BudgetedCostWorkScheduled", "CostVariance", "CostVarianceAtCompletion", "Created", "CurrentCostVariance", "Finish", "FinishVariance", "FinishVarianceMilliseconds", "FinishVarianceTimeSpan", "Id",
		"IsConfirmed", "IsOverAllocated", "IsPublished", "IsResponsePending", "IsUpdateNeeded", "LevelingDelay", "LevelingDelayMilliseconds", "LevelingDelayTimeSpan", "Modified", "Notes",
		"OvertimeCost", "RemainingCost", "RemainingOvertimeCost", "Resume", "ScheduleCostVariance", "Start", "StartVariance", "StartVarianceMilliseconds", "StartVarianceTimeSpan", "Stop",
		"WorkContourType", "WorkVariance", "WorkVarianceMilliseconds", "WorkVarianceTimeSpan"
	};

	private static string[] s_refProperties = new string[1] { "CustomFields" };

	private static Guid s_targetTypeId = new Guid("{aaced30f-e1e9-484f-b262-ae4e62b3359a}");

	protected override Type TargetType => typeof(Assignment);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.Assignment";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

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
		if (!(target is Assignment assignment))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualCostWorkPerformed":
			CheckBlockedGetProperty("ActualCostWorkPerformed", proxyContext);
			return assignment.ActualCostWorkPerformed;
		case "ActualOvertimeCost":
			CheckBlockedGetProperty("ActualOvertimeCost", proxyContext);
			return assignment.ActualOvertimeCost;
		case "BaselineCost":
			CheckBlockedGetProperty("BaselineCost", proxyContext);
			return assignment.BaselineCost;
		case "BaselineCostPerUse":
			CheckBlockedGetProperty("BaselineCostPerUse", proxyContext);
			return assignment.BaselineCostPerUse;
		case "BaselineFinish":
			CheckBlockedGetProperty("BaselineFinish", proxyContext);
			return assignment.BaselineFinish;
		case "BaselineStart":
			CheckBlockedGetProperty("BaselineStart", proxyContext);
			return assignment.BaselineStart;
		case "BaselineWork":
			CheckBlockedGetProperty("BaselineWork", proxyContext);
			return assignment.BaselineWork;
		case "BaselineWorkMilliseconds":
			CheckBlockedGetProperty("BaselineWorkMilliseconds", proxyContext);
			return assignment.BaselineWorkMilliseconds;
		case "BaselineWorkTimeSpan":
			CheckBlockedGetProperty("BaselineWorkTimeSpan", proxyContext);
			return assignment.BaselineWorkTimeSpan;
		case "BudgetedCostWorkPerformed":
			CheckBlockedGetProperty("BudgetedCostWorkPerformed", proxyContext);
			return assignment.BudgetedCostWorkPerformed;
		case "BudgetedCostWorkScheduled":
			CheckBlockedGetProperty("BudgetedCostWorkScheduled", proxyContext);
			return assignment.BudgetedCostWorkScheduled;
		case "CostVariance":
			CheckBlockedGetProperty("CostVariance", proxyContext);
			return assignment.CostVariance;
		case "CostVarianceAtCompletion":
			CheckBlockedGetProperty("CostVarianceAtCompletion", proxyContext);
			return assignment.CostVarianceAtCompletion;
		case "Created":
			CheckBlockedGetProperty("Created", proxyContext);
			return assignment.Created;
		case "CurrentCostVariance":
			CheckBlockedGetProperty("CurrentCostVariance", proxyContext);
			return assignment.CurrentCostVariance;
		case "CustomFields":
			CheckBlockedGetProperty("CustomFields", proxyContext);
			return assignment.CustomFields;
		case "Finish":
			CheckBlockedGetProperty("Finish", proxyContext);
			return assignment.Finish;
		case "FinishVariance":
			CheckBlockedGetProperty("FinishVariance", proxyContext);
			return assignment.FinishVariance;
		case "FinishVarianceMilliseconds":
			CheckBlockedGetProperty("FinishVarianceMilliseconds", proxyContext);
			return assignment.FinishVarianceMilliseconds;
		case "FinishVarianceTimeSpan":
			CheckBlockedGetProperty("FinishVarianceTimeSpan", proxyContext);
			return assignment.FinishVarianceTimeSpan;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return assignment.Id;
		case "IsConfirmed":
			CheckBlockedGetProperty("IsConfirmed", proxyContext);
			return assignment.IsConfirmed;
		case "IsOverAllocated":
			CheckBlockedGetProperty("IsOverAllocated", proxyContext);
			return assignment.IsOverAllocated;
		case "IsPublished":
			CheckBlockedGetProperty("IsPublished", proxyContext);
			return assignment.IsPublished;
		case "IsResponsePending":
			CheckBlockedGetProperty("IsResponsePending", proxyContext);
			return assignment.IsResponsePending;
		case "IsUpdateNeeded":
			CheckBlockedGetProperty("IsUpdateNeeded", proxyContext);
			return assignment.IsUpdateNeeded;
		case "LevelingDelay":
			CheckBlockedGetProperty("LevelingDelay", proxyContext);
			return assignment.LevelingDelay;
		case "LevelingDelayMilliseconds":
			CheckBlockedGetProperty("LevelingDelayMilliseconds", proxyContext);
			return assignment.LevelingDelayMilliseconds;
		case "LevelingDelayTimeSpan":
			CheckBlockedGetProperty("LevelingDelayTimeSpan", proxyContext);
			return assignment.LevelingDelayTimeSpan;
		case "Modified":
			CheckBlockedGetProperty("Modified", proxyContext);
			return assignment.Modified;
		case "Notes":
			CheckBlockedGetProperty("Notes", proxyContext);
			return assignment.Notes;
		case "OvertimeCost":
			CheckBlockedGetProperty("OvertimeCost", proxyContext);
			return assignment.OvertimeCost;
		case "RemainingCost":
			CheckBlockedGetProperty("RemainingCost", proxyContext);
			return assignment.RemainingCost;
		case "RemainingOvertimeCost":
			CheckBlockedGetProperty("RemainingOvertimeCost", proxyContext);
			return assignment.RemainingOvertimeCost;
		case "Resume":
			CheckBlockedGetProperty("Resume", proxyContext);
			return assignment.Resume;
		case "ScheduleCostVariance":
			CheckBlockedGetProperty("ScheduleCostVariance", proxyContext);
			return assignment.ScheduleCostVariance;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return assignment.Start;
		case "StartVariance":
			CheckBlockedGetProperty("StartVariance", proxyContext);
			return assignment.StartVariance;
		case "StartVarianceMilliseconds":
			CheckBlockedGetProperty("StartVarianceMilliseconds", proxyContext);
			return assignment.StartVarianceMilliseconds;
		case "StartVarianceTimeSpan":
			CheckBlockedGetProperty("StartVarianceTimeSpan", proxyContext);
			return assignment.StartVarianceTimeSpan;
		case "Stop":
			CheckBlockedGetProperty("Stop", proxyContext);
			return assignment.Stop;
		case "WorkContourType":
			CheckBlockedGetProperty("WorkContourType", proxyContext);
			return assignment.WorkContourType;
		case "WorkVariance":
			CheckBlockedGetProperty("WorkVariance", proxyContext);
			return assignment.WorkVariance;
		case "WorkVarianceMilliseconds":
			CheckBlockedGetProperty("WorkVarianceMilliseconds", proxyContext);
			return assignment.WorkVarianceMilliseconds;
		case "WorkVarianceTimeSpan":
			CheckBlockedGetProperty("WorkVarianceTimeSpan", proxyContext);
			return assignment.WorkVarianceTimeSpan;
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
		if (!(target is Assignment assignment))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ActualCostWorkPerformed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualCostWorkPerformed", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.ActualCostWorkPerformed, proxyContext);
			break;
		case "ActualOvertimeCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.ActualOvertimeCost, proxyContext);
			break;
		case "BaselineCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.BaselineCost, proxyContext);
			break;
		case "BaselineCostPerUse":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineCostPerUse", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.BaselineCostPerUse, proxyContext);
			break;
		case "BaselineFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, assignment.BaselineFinish, proxyContext);
			break;
		case "BaselineStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, assignment.BaselineStart, proxyContext);
			break;
		case "BaselineWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, assignment.BaselineWork, proxyContext);
			break;
		case "BaselineWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, assignment.BaselineWorkMilliseconds, proxyContext);
			break;
		case "BaselineWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, assignment.BaselineWorkTimeSpan, proxyContext);
			break;
		case "BudgetedCostWorkPerformed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedCostWorkPerformed", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.BudgetedCostWorkPerformed, proxyContext);
			break;
		case "BudgetedCostWorkScheduled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedCostWorkScheduled", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.BudgetedCostWorkScheduled, proxyContext);
			break;
		case "CostVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostVariance", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.CostVariance, proxyContext);
			break;
		case "CostVarianceAtCompletion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostVarianceAtCompletion", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.CostVarianceAtCompletion, proxyContext);
			break;
		case "Created":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Created", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, assignment.Created, proxyContext);
			break;
		case "CurrentCostVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrentCostVariance", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.CurrentCostVariance, proxyContext);
			break;
		case "CustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, assignment.CustomFields, field.ObjectQuery, proxyContext);
			break;
		case "Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Finish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, assignment.Finish, proxyContext);
			break;
		case "FinishVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishVariance", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, assignment.FinishVariance, proxyContext);
			break;
		case "FinishVarianceMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishVarianceMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, assignment.FinishVarianceMilliseconds, proxyContext);
			break;
		case "FinishVarianceTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishVarianceTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, assignment.FinishVarianceTimeSpan, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, assignment.Id, proxyContext);
			break;
		case "IsConfirmed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsConfirmed", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, assignment.IsConfirmed, proxyContext);
			break;
		case "IsOverAllocated":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsOverAllocated", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, assignment.IsOverAllocated, proxyContext);
			break;
		case "IsPublished":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsPublished", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, assignment.IsPublished, proxyContext);
			break;
		case "IsResponsePending":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsResponsePending", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, assignment.IsResponsePending, proxyContext);
			break;
		case "IsUpdateNeeded":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsUpdateNeeded", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, assignment.IsUpdateNeeded, proxyContext);
			break;
		case "LevelingDelay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LevelingDelay", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, assignment.LevelingDelay, proxyContext);
			break;
		case "LevelingDelayMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LevelingDelayMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, assignment.LevelingDelayMilliseconds, proxyContext);
			break;
		case "LevelingDelayTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LevelingDelayTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, assignment.LevelingDelayTimeSpan, proxyContext);
			break;
		case "Modified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Modified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, assignment.Modified, proxyContext);
			break;
		case "Notes":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Notes", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, assignment.Notes, proxyContext);
			break;
		case "OvertimeCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.OvertimeCost, proxyContext);
			break;
		case "RemainingCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.RemainingCost, proxyContext);
			break;
		case "RemainingOvertimeCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.RemainingOvertimeCost, proxyContext);
			break;
		case "Resume":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Resume", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, assignment.Resume, proxyContext);
			break;
		case "ScheduleCostVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduleCostVariance", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, assignment.ScheduleCostVariance, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, assignment.Start, proxyContext);
			break;
		case "StartVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartVariance", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, assignment.StartVariance, proxyContext);
			break;
		case "StartVarianceMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartVarianceMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, assignment.StartVarianceMilliseconds, proxyContext);
			break;
		case "StartVarianceTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartVarianceTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, assignment.StartVarianceTimeSpan, proxyContext);
			break;
		case "Stop":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Stop", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, assignment.Stop, proxyContext);
			break;
		case "WorkContourType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkContourType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, assignment.WorkContourType, proxyContext);
			break;
		case "WorkVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkVariance", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, assignment.WorkVariance, proxyContext);
			break;
		case "WorkVarianceMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkVarianceMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, assignment.WorkVarianceMilliseconds, proxyContext);
			break;
		case "WorkVarianceTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkVarianceTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, assignment.WorkVarianceTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is Assignment assignment)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualCostWorkPerformed", proxyContext);
			writer.WriteName("ActualCostWorkPerformed");
			proxyContext.BeginPerformanceMarker("ActualCostWorkPerformed");
			DataConverter.WriteDouble(writer, assignment.ActualCostWorkPerformed, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCostWorkPerformed");
			CheckBlockedGetProperty("ActualOvertimeCost", proxyContext);
			writer.WriteName("ActualOvertimeCost");
			proxyContext.BeginPerformanceMarker("ActualOvertimeCost");
			DataConverter.WriteDouble(writer, assignment.ActualOvertimeCost, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeCost");
			CheckBlockedGetProperty("BaselineCost", proxyContext);
			writer.WriteName("BaselineCost");
			proxyContext.BeginPerformanceMarker("BaselineCost");
			DataConverter.WriteDouble(writer, assignment.BaselineCost, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineCost");
			CheckBlockedGetProperty("BaselineCostPerUse", proxyContext);
			writer.WriteName("BaselineCostPerUse");
			proxyContext.BeginPerformanceMarker("BaselineCostPerUse");
			DataConverter.WriteDouble(writer, assignment.BaselineCostPerUse, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineCostPerUse");
			CheckBlockedGetProperty("BaselineFinish", proxyContext);
			writer.WriteName("BaselineFinish");
			proxyContext.BeginPerformanceMarker("BaselineFinish");
			DataConverter.WriteDateTime(writer, assignment.BaselineFinish, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineFinish");
			CheckBlockedGetProperty("BaselineStart", proxyContext);
			writer.WriteName("BaselineStart");
			proxyContext.BeginPerformanceMarker("BaselineStart");
			DataConverter.WriteDateTime(writer, assignment.BaselineStart, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineStart");
			CheckBlockedGetProperty("BaselineWork", proxyContext);
			writer.WriteName("BaselineWork");
			proxyContext.BeginPerformanceMarker("BaselineWork");
			DataConverter.WriteString(writer, assignment.BaselineWork, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineWork");
			CheckBlockedGetProperty("BaselineWorkMilliseconds", proxyContext);
			writer.WriteName("BaselineWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("BaselineWorkMilliseconds");
			DataConverter.WriteInt32(writer, assignment.BaselineWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineWorkMilliseconds");
			CheckBlockedGetProperty("BaselineWorkTimeSpan", proxyContext);
			writer.WriteName("BaselineWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("BaselineWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, assignment.BaselineWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineWorkTimeSpan");
			CheckBlockedGetProperty("BudgetedCostWorkPerformed", proxyContext);
			writer.WriteName("BudgetedCostWorkPerformed");
			proxyContext.BeginPerformanceMarker("BudgetedCostWorkPerformed");
			DataConverter.WriteDouble(writer, assignment.BudgetedCostWorkPerformed, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedCostWorkPerformed");
			CheckBlockedGetProperty("BudgetedCostWorkScheduled", proxyContext);
			writer.WriteName("BudgetedCostWorkScheduled");
			proxyContext.BeginPerformanceMarker("BudgetedCostWorkScheduled");
			DataConverter.WriteDouble(writer, assignment.BudgetedCostWorkScheduled, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedCostWorkScheduled");
			CheckBlockedGetProperty("CostVariance", proxyContext);
			writer.WriteName("CostVariance");
			proxyContext.BeginPerformanceMarker("CostVariance");
			DataConverter.WriteDouble(writer, assignment.CostVariance, proxyContext);
			proxyContext.EndPerformanceMarker("CostVariance");
			CheckBlockedGetProperty("CostVarianceAtCompletion", proxyContext);
			writer.WriteName("CostVarianceAtCompletion");
			proxyContext.BeginPerformanceMarker("CostVarianceAtCompletion");
			DataConverter.WriteDouble(writer, assignment.CostVarianceAtCompletion, proxyContext);
			proxyContext.EndPerformanceMarker("CostVarianceAtCompletion");
			CheckBlockedGetProperty("Created", proxyContext);
			writer.WriteName("Created");
			proxyContext.BeginPerformanceMarker("Created");
			DataConverter.WriteDateTime(writer, assignment.Created, proxyContext);
			proxyContext.EndPerformanceMarker("Created");
			CheckBlockedGetProperty("CurrentCostVariance", proxyContext);
			writer.WriteName("CurrentCostVariance");
			proxyContext.BeginPerformanceMarker("CurrentCostVariance");
			DataConverter.WriteDouble(writer, assignment.CurrentCostVariance, proxyContext);
			proxyContext.EndPerformanceMarker("CurrentCostVariance");
			CheckBlockedGetProperty("Finish", proxyContext);
			writer.WriteName("Finish");
			proxyContext.BeginPerformanceMarker("Finish");
			DataConverter.WriteDateTime(writer, assignment.Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Finish");
			CheckBlockedGetProperty("FinishVariance", proxyContext);
			writer.WriteName("FinishVariance");
			proxyContext.BeginPerformanceMarker("FinishVariance");
			DataConverter.WriteString(writer, assignment.FinishVariance, proxyContext);
			proxyContext.EndPerformanceMarker("FinishVariance");
			CheckBlockedGetProperty("FinishVarianceMilliseconds", proxyContext);
			writer.WriteName("FinishVarianceMilliseconds");
			proxyContext.BeginPerformanceMarker("FinishVarianceMilliseconds");
			DataConverter.WriteInt32(writer, assignment.FinishVarianceMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("FinishVarianceMilliseconds");
			CheckBlockedGetProperty("FinishVarianceTimeSpan", proxyContext);
			writer.WriteName("FinishVarianceTimeSpan");
			proxyContext.BeginPerformanceMarker("FinishVarianceTimeSpan");
			DataConverter.WriteTimeSpan(writer, assignment.FinishVarianceTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("FinishVarianceTimeSpan");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, assignment.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsConfirmed", proxyContext);
			writer.WriteName("IsConfirmed");
			proxyContext.BeginPerformanceMarker("IsConfirmed");
			DataConverter.WriteBoolean(writer, assignment.IsConfirmed, proxyContext);
			proxyContext.EndPerformanceMarker("IsConfirmed");
			CheckBlockedGetProperty("IsOverAllocated", proxyContext);
			writer.WriteName("IsOverAllocated");
			proxyContext.BeginPerformanceMarker("IsOverAllocated");
			DataConverter.WriteBoolean(writer, assignment.IsOverAllocated, proxyContext);
			proxyContext.EndPerformanceMarker("IsOverAllocated");
			CheckBlockedGetProperty("IsPublished", proxyContext);
			writer.WriteName("IsPublished");
			proxyContext.BeginPerformanceMarker("IsPublished");
			DataConverter.WriteBoolean(writer, assignment.IsPublished, proxyContext);
			proxyContext.EndPerformanceMarker("IsPublished");
			CheckBlockedGetProperty("IsResponsePending", proxyContext);
			writer.WriteName("IsResponsePending");
			proxyContext.BeginPerformanceMarker("IsResponsePending");
			DataConverter.WriteBoolean(writer, assignment.IsResponsePending, proxyContext);
			proxyContext.EndPerformanceMarker("IsResponsePending");
			CheckBlockedGetProperty("IsUpdateNeeded", proxyContext);
			writer.WriteName("IsUpdateNeeded");
			proxyContext.BeginPerformanceMarker("IsUpdateNeeded");
			DataConverter.WriteBoolean(writer, assignment.IsUpdateNeeded, proxyContext);
			proxyContext.EndPerformanceMarker("IsUpdateNeeded");
			CheckBlockedGetProperty("LevelingDelay", proxyContext);
			writer.WriteName("LevelingDelay");
			proxyContext.BeginPerformanceMarker("LevelingDelay");
			DataConverter.WriteString(writer, assignment.LevelingDelay, proxyContext);
			proxyContext.EndPerformanceMarker("LevelingDelay");
			CheckBlockedGetProperty("LevelingDelayMilliseconds", proxyContext);
			writer.WriteName("LevelingDelayMilliseconds");
			proxyContext.BeginPerformanceMarker("LevelingDelayMilliseconds");
			DataConverter.WriteInt32(writer, assignment.LevelingDelayMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("LevelingDelayMilliseconds");
			CheckBlockedGetProperty("LevelingDelayTimeSpan", proxyContext);
			writer.WriteName("LevelingDelayTimeSpan");
			proxyContext.BeginPerformanceMarker("LevelingDelayTimeSpan");
			DataConverter.WriteTimeSpan(writer, assignment.LevelingDelayTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("LevelingDelayTimeSpan");
			CheckBlockedGetProperty("Modified", proxyContext);
			writer.WriteName("Modified");
			proxyContext.BeginPerformanceMarker("Modified");
			DataConverter.WriteDateTime(writer, assignment.Modified, proxyContext);
			proxyContext.EndPerformanceMarker("Modified");
			CheckBlockedGetProperty("Notes", proxyContext);
			writer.WriteName("Notes");
			proxyContext.BeginPerformanceMarker("Notes");
			DataConverter.WriteString(writer, assignment.Notes, proxyContext);
			proxyContext.EndPerformanceMarker("Notes");
			CheckBlockedGetProperty("OvertimeCost", proxyContext);
			writer.WriteName("OvertimeCost");
			proxyContext.BeginPerformanceMarker("OvertimeCost");
			DataConverter.WriteDouble(writer, assignment.OvertimeCost, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeCost");
			CheckBlockedGetProperty("RemainingCost", proxyContext);
			writer.WriteName("RemainingCost");
			proxyContext.BeginPerformanceMarker("RemainingCost");
			DataConverter.WriteDouble(writer, assignment.RemainingCost, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingCost");
			CheckBlockedGetProperty("RemainingOvertimeCost", proxyContext);
			writer.WriteName("RemainingOvertimeCost");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeCost");
			DataConverter.WriteDouble(writer, assignment.RemainingOvertimeCost, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeCost");
			CheckBlockedGetProperty("Resume", proxyContext);
			writer.WriteName("Resume");
			proxyContext.BeginPerformanceMarker("Resume");
			DataConverter.WriteDateTime(writer, assignment.Resume, proxyContext);
			proxyContext.EndPerformanceMarker("Resume");
			CheckBlockedGetProperty("ScheduleCostVariance", proxyContext);
			writer.WriteName("ScheduleCostVariance");
			proxyContext.BeginPerformanceMarker("ScheduleCostVariance");
			DataConverter.WriteDouble(writer, assignment.ScheduleCostVariance, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduleCostVariance");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, assignment.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
			CheckBlockedGetProperty("StartVariance", proxyContext);
			writer.WriteName("StartVariance");
			proxyContext.BeginPerformanceMarker("StartVariance");
			DataConverter.WriteString(writer, assignment.StartVariance, proxyContext);
			proxyContext.EndPerformanceMarker("StartVariance");
			CheckBlockedGetProperty("StartVarianceMilliseconds", proxyContext);
			writer.WriteName("StartVarianceMilliseconds");
			proxyContext.BeginPerformanceMarker("StartVarianceMilliseconds");
			DataConverter.WriteInt32(writer, assignment.StartVarianceMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("StartVarianceMilliseconds");
			CheckBlockedGetProperty("StartVarianceTimeSpan", proxyContext);
			writer.WriteName("StartVarianceTimeSpan");
			proxyContext.BeginPerformanceMarker("StartVarianceTimeSpan");
			DataConverter.WriteTimeSpan(writer, assignment.StartVarianceTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("StartVarianceTimeSpan");
			CheckBlockedGetProperty("Stop", proxyContext);
			writer.WriteName("Stop");
			proxyContext.BeginPerformanceMarker("Stop");
			DataConverter.WriteDateTime(writer, assignment.Stop, proxyContext);
			proxyContext.EndPerformanceMarker("Stop");
			CheckBlockedGetProperty("WorkContourType", proxyContext);
			writer.WriteName("WorkContourType");
			proxyContext.BeginPerformanceMarker("WorkContourType");
			DataConverter.WriteEnum(writer, assignment.WorkContourType, proxyContext);
			proxyContext.EndPerformanceMarker("WorkContourType");
			CheckBlockedGetProperty("WorkVariance", proxyContext);
			writer.WriteName("WorkVariance");
			proxyContext.BeginPerformanceMarker("WorkVariance");
			DataConverter.WriteString(writer, assignment.WorkVariance, proxyContext);
			proxyContext.EndPerformanceMarker("WorkVariance");
			CheckBlockedGetProperty("WorkVarianceMilliseconds", proxyContext);
			writer.WriteName("WorkVarianceMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkVarianceMilliseconds");
			DataConverter.WriteInt32(writer, assignment.WorkVarianceMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkVarianceMilliseconds");
			CheckBlockedGetProperty("WorkVarianceTimeSpan", proxyContext);
			writer.WriteName("WorkVarianceTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkVarianceTimeSpan");
			DataConverter.WriteTimeSpan(writer, assignment.WorkVarianceTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("WorkVarianceTimeSpan");
		}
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
			Name = "ActualCostWorkPerformed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "ActualCostWorkPerformed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualOvertimeCost",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "ActualOvertimeCost",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaselineCost",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "BaselineCost",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaselineCostPerUse",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "BaselineCostPerUse",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaselineFinish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "BaselineFinish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaselineStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "BaselineStart",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaselineWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BaselineWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaselineWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "BaselineWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaselineWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "BaselineWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BudgetedCostWorkPerformed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "BudgetedCostWorkPerformed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BudgetedCostWorkScheduled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "BudgetedCostWorkScheduled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CostVariance",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "CostVariance",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CostVarianceAtCompletion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "CostVarianceAtCompletion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Created",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Created",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CurrentCostVariance",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "CurrentCostVariance",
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
			Name = "FinishVariance",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FinishVariance",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FinishVarianceMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "FinishVarianceMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FinishVarianceTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "FinishVarianceTimeSpan",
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
			ReadOnly = true,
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
			Name = "IsOverAllocated",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsOverAllocated",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsPublished",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsPublished",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsResponsePending",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsResponsePending",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsUpdateNeeded",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsUpdateNeeded",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LevelingDelay",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LevelingDelay",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LevelingDelayMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "LevelingDelayMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LevelingDelayTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "LevelingDelayTimeSpan",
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
			Name = "Notes",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Notes",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeCost",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "OvertimeCost",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingCost",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "RemainingCost",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingOvertimeCost",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "RemainingOvertimeCost",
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
			ReadOnly = true,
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
			Name = "ScheduleCostVariance",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "ScheduleCostVariance",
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
			Name = "StartVariance",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StartVariance",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartVarianceMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "StartVarianceMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartVarianceTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "StartVarianceTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Stop",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Stop",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkContourType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Microsoft.Office.Project.Server.Library.Assignment.WorkContourType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = Microsoft.Office.Project.Server.Library.Assignment.WorkContourType.Flat,
			OriginalName = "WorkContourType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkVariance",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkVariance",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkVarianceMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "WorkVarianceMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkVarianceTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "WorkVarianceTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
