using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(Task), TargetTypeId = "{007c628f-e1dd-4787-8bcd-7831952571f2}")]
internal class TaskServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[108]
	{
		"ActualCostWorkPerformed", "ActualDuration", "ActualDurationMilliseconds", "ActualDurationTimeSpan", "ActualOvertimeCost", "ActualOvertimeWork", "ActualOvertimeWorkMilliseconds", "ActualOvertimeWorkTimeSpan", "BaselineCost", "BaselineDuration",
		"BaselineDurationMilliseconds", "BaselineDurationTimeSpan", "BaselineFinish", "BaselineStart", "BaselineWork", "BaselineWorkMilliseconds", "BaselineWorkTimeSpan", "BudgetCost", "BudgetedCostWorkPerformed", "BudgetedCostWorkScheduled",
		"Contact", "CostPerformanceIndex", "CostVariance", "CostVarianceAtCompletion", "CostVariancePercentage", "Created", "CurrentCostVariance", "DurationVariance", "DurationVarianceMilliseconds", "DurationVarianceTimeSpan",
		"EarliestFinish", "EarliestStart", "EstimateAtCompletion", "ExternalProjectUid", "ExternalTaskUid", "FinishSlack", "FinishSlackMilliseconds", "FinishSlackTimeSpan", "FinishVariance", "FinishVarianceMilliseconds",
		"FinishVarianceTimeSpan", "FixedCostAccrual", "FreeSlack", "FreeSlackMilliseconds", "FreeSlackTimeSpan", "Id", "IgnoreResourceCalendar", "IsCritical", "IsDurationEstimate", "IsExternalTask",
		"IsOverAllocated", "IsRecurring", "IsRecurringSummary", "IsRolledUp", "IsSubProject", "IsSubProjectReadOnly", "IsSubProjectScheduledFromFinish", "IsSummary", "LatestFinish", "LatestStart",
		"LevelingDelay", "LevelingDelayMilliseconds", "LevelingDelayTimeSpan", "Modified", "Notes", "OutlinePosition", "OvertimeCost", "OvertimeWork", "OvertimeWorkMilliseconds", "OvertimeWorkTimeSpan",
		"PercentWorkComplete", "PreLevelingFinish", "PreLevelingStart", "RegularWork", "RegularWorkMilliseconds", "RegularWorkTimeSpan", "RemainingCost", "RemainingOvertimeCost", "RemainingOvertimeWork", "RemainingOvertimeWorkMilliseconds",
		"RemainingOvertimeWorkTimeSpan", "RemainingWork", "RemainingWorkMilliseconds", "RemainingWorkTimeSpan", "Resume", "ScheduleCostVariance", "ScheduledDuration", "ScheduledDurationMilliseconds", "ScheduledDurationTimeSpan", "ScheduledFinish",
		"ScheduledStart", "SchedulePerformanceIndex", "ScheduleVariancePercentage", "StartSlack", "StartSlackMilliseconds", "StartSlackTimeSpan", "StartVariance", "StartVarianceMilliseconds", "StartVarianceTimeSpan", "Stop",
		"ToCompletePerformanceIndex", "TotalSlack", "TotalSlackMilliseconds", "TotalSlackTimeSpan", "WorkBreakdownStructure", "WorkVariance", "WorkVarianceMilliseconds", "WorkVarianceTimeSpan"
	};

	private static string[] s_refProperties = new string[2] { "CustomFields", "SubProject" };

	private static Guid s_targetTypeId = new Guid("{007c628f-e1dd-4787-8bcd-7831952571f2}");

	protected override Type TargetType => typeof(Task);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.Task";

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
		if (!(target is Task task))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualCostWorkPerformed":
			CheckBlockedGetProperty("ActualCostWorkPerformed", proxyContext);
			return task.ActualCostWorkPerformed;
		case "ActualDuration":
			CheckBlockedGetProperty("ActualDuration", proxyContext);
			return task.ActualDuration;
		case "ActualDurationMilliseconds":
			CheckBlockedGetProperty("ActualDurationMilliseconds", proxyContext);
			return task.ActualDurationMilliseconds;
		case "ActualDurationTimeSpan":
			CheckBlockedGetProperty("ActualDurationTimeSpan", proxyContext);
			return task.ActualDurationTimeSpan;
		case "ActualOvertimeCost":
			CheckBlockedGetProperty("ActualOvertimeCost", proxyContext);
			return task.ActualOvertimeCost;
		case "ActualOvertimeWork":
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			return task.ActualOvertimeWork;
		case "ActualOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			return task.ActualOvertimeWorkMilliseconds;
		case "ActualOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			return task.ActualOvertimeWorkTimeSpan;
		case "BaselineCost":
			CheckBlockedGetProperty("BaselineCost", proxyContext);
			return task.BaselineCost;
		case "BaselineDuration":
			CheckBlockedGetProperty("BaselineDuration", proxyContext);
			return task.BaselineDuration;
		case "BaselineDurationMilliseconds":
			CheckBlockedGetProperty("BaselineDurationMilliseconds", proxyContext);
			return task.BaselineDurationMilliseconds;
		case "BaselineDurationTimeSpan":
			CheckBlockedGetProperty("BaselineDurationTimeSpan", proxyContext);
			return task.BaselineDurationTimeSpan;
		case "BaselineFinish":
			CheckBlockedGetProperty("BaselineFinish", proxyContext);
			return task.BaselineFinish;
		case "BaselineStart":
			CheckBlockedGetProperty("BaselineStart", proxyContext);
			return task.BaselineStart;
		case "BaselineWork":
			CheckBlockedGetProperty("BaselineWork", proxyContext);
			return task.BaselineWork;
		case "BaselineWorkMilliseconds":
			CheckBlockedGetProperty("BaselineWorkMilliseconds", proxyContext);
			return task.BaselineWorkMilliseconds;
		case "BaselineWorkTimeSpan":
			CheckBlockedGetProperty("BaselineWorkTimeSpan", proxyContext);
			return task.BaselineWorkTimeSpan;
		case "BudgetCost":
			CheckBlockedGetProperty("BudgetCost", proxyContext);
			return task.BudgetCost;
		case "BudgetedCostWorkPerformed":
			CheckBlockedGetProperty("BudgetedCostWorkPerformed", proxyContext);
			return task.BudgetedCostWorkPerformed;
		case "BudgetedCostWorkScheduled":
			CheckBlockedGetProperty("BudgetedCostWorkScheduled", proxyContext);
			return task.BudgetedCostWorkScheduled;
		case "Contact":
			CheckBlockedGetProperty("Contact", proxyContext);
			return task.Contact;
		case "CostPerformanceIndex":
			CheckBlockedGetProperty("CostPerformanceIndex", proxyContext);
			return task.CostPerformanceIndex;
		case "CostVariance":
			CheckBlockedGetProperty("CostVariance", proxyContext);
			return task.CostVariance;
		case "CostVarianceAtCompletion":
			CheckBlockedGetProperty("CostVarianceAtCompletion", proxyContext);
			return task.CostVarianceAtCompletion;
		case "CostVariancePercentage":
			CheckBlockedGetProperty("CostVariancePercentage", proxyContext);
			return task.CostVariancePercentage;
		case "Created":
			CheckBlockedGetProperty("Created", proxyContext);
			return task.Created;
		case "CurrentCostVariance":
			CheckBlockedGetProperty("CurrentCostVariance", proxyContext);
			return task.CurrentCostVariance;
		case "CustomFields":
			CheckBlockedGetProperty("CustomFields", proxyContext);
			return task.CustomFields;
		case "DurationVariance":
			CheckBlockedGetProperty("DurationVariance", proxyContext);
			return task.DurationVariance;
		case "DurationVarianceMilliseconds":
			CheckBlockedGetProperty("DurationVarianceMilliseconds", proxyContext);
			return task.DurationVarianceMilliseconds;
		case "DurationVarianceTimeSpan":
			CheckBlockedGetProperty("DurationVarianceTimeSpan", proxyContext);
			return task.DurationVarianceTimeSpan;
		case "EarliestFinish":
			CheckBlockedGetProperty("EarliestFinish", proxyContext);
			return task.EarliestFinish;
		case "EarliestStart":
			CheckBlockedGetProperty("EarliestStart", proxyContext);
			return task.EarliestStart;
		case "EstimateAtCompletion":
			CheckBlockedGetProperty("EstimateAtCompletion", proxyContext);
			return task.EstimateAtCompletion;
		case "ExternalProjectUid":
			CheckBlockedGetProperty("ExternalProjectUid", proxyContext);
			return task.ExternalProjectUid;
		case "ExternalTaskUid":
			CheckBlockedGetProperty("ExternalTaskUid", proxyContext);
			return task.ExternalTaskUid;
		case "FinishSlack":
			CheckBlockedGetProperty("FinishSlack", proxyContext);
			return task.FinishSlack;
		case "FinishSlackMilliseconds":
			CheckBlockedGetProperty("FinishSlackMilliseconds", proxyContext);
			return task.FinishSlackMilliseconds;
		case "FinishSlackTimeSpan":
			CheckBlockedGetProperty("FinishSlackTimeSpan", proxyContext);
			return task.FinishSlackTimeSpan;
		case "FinishVariance":
			CheckBlockedGetProperty("FinishVariance", proxyContext);
			return task.FinishVariance;
		case "FinishVarianceMilliseconds":
			CheckBlockedGetProperty("FinishVarianceMilliseconds", proxyContext);
			return task.FinishVarianceMilliseconds;
		case "FinishVarianceTimeSpan":
			CheckBlockedGetProperty("FinishVarianceTimeSpan", proxyContext);
			return task.FinishVarianceTimeSpan;
		case "FixedCostAccrual":
			CheckBlockedGetProperty("FixedCostAccrual", proxyContext);
			return task.FixedCostAccrual;
		case "FreeSlack":
			CheckBlockedGetProperty("FreeSlack", proxyContext);
			return task.FreeSlack;
		case "FreeSlackMilliseconds":
			CheckBlockedGetProperty("FreeSlackMilliseconds", proxyContext);
			return task.FreeSlackMilliseconds;
		case "FreeSlackTimeSpan":
			CheckBlockedGetProperty("FreeSlackTimeSpan", proxyContext);
			return task.FreeSlackTimeSpan;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return task.Id;
		case "IgnoreResourceCalendar":
			CheckBlockedGetProperty("IgnoreResourceCalendar", proxyContext);
			return task.IgnoreResourceCalendar;
		case "IsCritical":
			CheckBlockedGetProperty("IsCritical", proxyContext);
			return task.IsCritical;
		case "IsDurationEstimate":
			CheckBlockedGetProperty("IsDurationEstimate", proxyContext);
			return task.IsDurationEstimate;
		case "IsExternalTask":
			CheckBlockedGetProperty("IsExternalTask", proxyContext);
			return task.IsExternalTask;
		case "IsOverAllocated":
			CheckBlockedGetProperty("IsOverAllocated", proxyContext);
			return task.IsOverAllocated;
		case "IsRecurring":
			CheckBlockedGetProperty("IsRecurring", proxyContext);
			return task.IsRecurring;
		case "IsRecurringSummary":
			CheckBlockedGetProperty("IsRecurringSummary", proxyContext);
			return task.IsRecurringSummary;
		case "IsRolledUp":
			CheckBlockedGetProperty("IsRolledUp", proxyContext);
			return task.IsRolledUp;
		case "IsSubProject":
			CheckBlockedGetProperty("IsSubProject", proxyContext);
			return task.IsSubProject;
		case "IsSubProjectReadOnly":
			CheckBlockedGetProperty("IsSubProjectReadOnly", proxyContext);
			return task.IsSubProjectReadOnly;
		case "IsSubProjectScheduledFromFinish":
			CheckBlockedGetProperty("IsSubProjectScheduledFromFinish", proxyContext);
			return task.IsSubProjectScheduledFromFinish;
		case "IsSummary":
			CheckBlockedGetProperty("IsSummary", proxyContext);
			return task.IsSummary;
		case "LatestFinish":
			CheckBlockedGetProperty("LatestFinish", proxyContext);
			return task.LatestFinish;
		case "LatestStart":
			CheckBlockedGetProperty("LatestStart", proxyContext);
			return task.LatestStart;
		case "LevelingDelay":
			CheckBlockedGetProperty("LevelingDelay", proxyContext);
			return task.LevelingDelay;
		case "LevelingDelayMilliseconds":
			CheckBlockedGetProperty("LevelingDelayMilliseconds", proxyContext);
			return task.LevelingDelayMilliseconds;
		case "LevelingDelayTimeSpan":
			CheckBlockedGetProperty("LevelingDelayTimeSpan", proxyContext);
			return task.LevelingDelayTimeSpan;
		case "Modified":
			CheckBlockedGetProperty("Modified", proxyContext);
			return task.Modified;
		case "Notes":
			CheckBlockedGetProperty("Notes", proxyContext);
			return task.Notes;
		case "OutlinePosition":
			CheckBlockedGetProperty("OutlinePosition", proxyContext);
			return task.OutlinePosition;
		case "OvertimeCost":
			CheckBlockedGetProperty("OvertimeCost", proxyContext);
			return task.OvertimeCost;
		case "OvertimeWork":
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			return task.OvertimeWork;
		case "OvertimeWorkMilliseconds":
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			return task.OvertimeWorkMilliseconds;
		case "OvertimeWorkTimeSpan":
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			return task.OvertimeWorkTimeSpan;
		case "PercentWorkComplete":
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			return task.PercentWorkComplete;
		case "PreLevelingFinish":
			CheckBlockedGetProperty("PreLevelingFinish", proxyContext);
			return task.PreLevelingFinish;
		case "PreLevelingStart":
			CheckBlockedGetProperty("PreLevelingStart", proxyContext);
			return task.PreLevelingStart;
		case "RegularWork":
			CheckBlockedGetProperty("RegularWork", proxyContext);
			return task.RegularWork;
		case "RegularWorkMilliseconds":
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			return task.RegularWorkMilliseconds;
		case "RegularWorkTimeSpan":
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			return task.RegularWorkTimeSpan;
		case "RemainingCost":
			CheckBlockedGetProperty("RemainingCost", proxyContext);
			return task.RemainingCost;
		case "RemainingOvertimeCost":
			CheckBlockedGetProperty("RemainingOvertimeCost", proxyContext);
			return task.RemainingOvertimeCost;
		case "RemainingOvertimeWork":
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			return task.RemainingOvertimeWork;
		case "RemainingOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			return task.RemainingOvertimeWorkMilliseconds;
		case "RemainingOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			return task.RemainingOvertimeWorkTimeSpan;
		case "RemainingWork":
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			return task.RemainingWork;
		case "RemainingWorkMilliseconds":
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			return task.RemainingWorkMilliseconds;
		case "RemainingWorkTimeSpan":
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			return task.RemainingWorkTimeSpan;
		case "Resume":
			CheckBlockedGetProperty("Resume", proxyContext);
			return task.Resume;
		case "ScheduleCostVariance":
			CheckBlockedGetProperty("ScheduleCostVariance", proxyContext);
			return task.ScheduleCostVariance;
		case "ScheduledDuration":
			CheckBlockedGetProperty("ScheduledDuration", proxyContext);
			return task.ScheduledDuration;
		case "ScheduledDurationMilliseconds":
			CheckBlockedGetProperty("ScheduledDurationMilliseconds", proxyContext);
			return task.ScheduledDurationMilliseconds;
		case "ScheduledDurationTimeSpan":
			CheckBlockedGetProperty("ScheduledDurationTimeSpan", proxyContext);
			return task.ScheduledDurationTimeSpan;
		case "ScheduledFinish":
			CheckBlockedGetProperty("ScheduledFinish", proxyContext);
			return task.ScheduledFinish;
		case "ScheduledStart":
			CheckBlockedGetProperty("ScheduledStart", proxyContext);
			return task.ScheduledStart;
		case "SchedulePerformanceIndex":
			CheckBlockedGetProperty("SchedulePerformanceIndex", proxyContext);
			return task.SchedulePerformanceIndex;
		case "ScheduleVariancePercentage":
			CheckBlockedGetProperty("ScheduleVariancePercentage", proxyContext);
			return task.ScheduleVariancePercentage;
		case "StartSlack":
			CheckBlockedGetProperty("StartSlack", proxyContext);
			return task.StartSlack;
		case "StartSlackMilliseconds":
			CheckBlockedGetProperty("StartSlackMilliseconds", proxyContext);
			return task.StartSlackMilliseconds;
		case "StartSlackTimeSpan":
			CheckBlockedGetProperty("StartSlackTimeSpan", proxyContext);
			return task.StartSlackTimeSpan;
		case "StartVariance":
			CheckBlockedGetProperty("StartVariance", proxyContext);
			return task.StartVariance;
		case "StartVarianceMilliseconds":
			CheckBlockedGetProperty("StartVarianceMilliseconds", proxyContext);
			return task.StartVarianceMilliseconds;
		case "StartVarianceTimeSpan":
			CheckBlockedGetProperty("StartVarianceTimeSpan", proxyContext);
			return task.StartVarianceTimeSpan;
		case "Stop":
			CheckBlockedGetProperty("Stop", proxyContext);
			return task.Stop;
		case "SubProject":
			CheckBlockedGetProperty("SubProject", proxyContext);
			return task.SubProject;
		case "ToCompletePerformanceIndex":
			CheckBlockedGetProperty("ToCompletePerformanceIndex", proxyContext);
			return task.ToCompletePerformanceIndex;
		case "TotalSlack":
			CheckBlockedGetProperty("TotalSlack", proxyContext);
			return task.TotalSlack;
		case "TotalSlackMilliseconds":
			CheckBlockedGetProperty("TotalSlackMilliseconds", proxyContext);
			return task.TotalSlackMilliseconds;
		case "TotalSlackTimeSpan":
			CheckBlockedGetProperty("TotalSlackTimeSpan", proxyContext);
			return task.TotalSlackTimeSpan;
		case "WorkBreakdownStructure":
			CheckBlockedGetProperty("WorkBreakdownStructure", proxyContext);
			return task.WorkBreakdownStructure;
		case "WorkVariance":
			CheckBlockedGetProperty("WorkVariance", proxyContext);
			return task.WorkVariance;
		case "WorkVarianceMilliseconds":
			CheckBlockedGetProperty("WorkVarianceMilliseconds", proxyContext);
			return task.WorkVarianceMilliseconds;
		case "WorkVarianceTimeSpan":
			CheckBlockedGetProperty("WorkVarianceTimeSpan", proxyContext);
			return task.WorkVarianceTimeSpan;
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
		if (!(target is Task task))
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
			DataConverter.WriteDouble(writer, task.ActualCostWorkPerformed, proxyContext);
			break;
		case "ActualDuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualDuration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.ActualDuration, proxyContext);
			break;
		case "ActualDurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualDurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.ActualDurationMilliseconds, proxyContext);
			break;
		case "ActualDurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualDurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.ActualDurationTimeSpan, proxyContext);
			break;
		case "ActualOvertimeCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.ActualOvertimeCost, proxyContext);
			break;
		case "ActualOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.ActualOvertimeWork, proxyContext);
			break;
		case "ActualOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.ActualOvertimeWorkMilliseconds, proxyContext);
			break;
		case "ActualOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.ActualOvertimeWorkTimeSpan, proxyContext);
			break;
		case "BaselineCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.BaselineCost, proxyContext);
			break;
		case "BaselineDuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineDuration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.BaselineDuration, proxyContext);
			break;
		case "BaselineDurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineDurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.BaselineDurationMilliseconds, proxyContext);
			break;
		case "BaselineDurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineDurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.BaselineDurationTimeSpan, proxyContext);
			break;
		case "BaselineFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.BaselineFinish, proxyContext);
			break;
		case "BaselineStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.BaselineStart, proxyContext);
			break;
		case "BaselineWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.BaselineWork, proxyContext);
			break;
		case "BaselineWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.BaselineWorkMilliseconds, proxyContext);
			break;
		case "BaselineWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.BaselineWorkTimeSpan, proxyContext);
			break;
		case "BudgetCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.BudgetCost, proxyContext);
			break;
		case "BudgetedCostWorkPerformed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedCostWorkPerformed", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.BudgetedCostWorkPerformed, proxyContext);
			break;
		case "BudgetedCostWorkScheduled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedCostWorkScheduled", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.BudgetedCostWorkScheduled, proxyContext);
			break;
		case "Contact":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Contact", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.Contact, proxyContext);
			break;
		case "CostPerformanceIndex":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostPerformanceIndex", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.CostPerformanceIndex, proxyContext);
			break;
		case "CostVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostVariance", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.CostVariance, proxyContext);
			break;
		case "CostVarianceAtCompletion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostVarianceAtCompletion", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.CostVarianceAtCompletion, proxyContext);
			break;
		case "CostVariancePercentage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostVariancePercentage", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.CostVariancePercentage, proxyContext);
			break;
		case "Created":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Created", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.Created, proxyContext);
			break;
		case "CurrentCostVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrentCostVariance", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.CurrentCostVariance, proxyContext);
			break;
		case "CustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, task.CustomFields, field.ObjectQuery, proxyContext);
			break;
		case "DurationVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationVariance", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.DurationVariance, proxyContext);
			break;
		case "DurationVarianceMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationVarianceMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.DurationVarianceMilliseconds, proxyContext);
			break;
		case "DurationVarianceTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationVarianceTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.DurationVarianceTimeSpan, proxyContext);
			break;
		case "EarliestFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EarliestFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.EarliestFinish, proxyContext);
			break;
		case "EarliestStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EarliestStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.EarliestStart, proxyContext);
			break;
		case "EstimateAtCompletion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EstimateAtCompletion", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.EstimateAtCompletion, proxyContext);
			break;
		case "ExternalProjectUid":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExternalProjectUid", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, task.ExternalProjectUid, proxyContext);
			break;
		case "ExternalTaskUid":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExternalTaskUid", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, task.ExternalTaskUid, proxyContext);
			break;
		case "FinishSlack":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishSlack", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.FinishSlack, proxyContext);
			break;
		case "FinishSlackMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishSlackMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.FinishSlackMilliseconds, proxyContext);
			break;
		case "FinishSlackTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishSlackTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.FinishSlackTimeSpan, proxyContext);
			break;
		case "FinishVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishVariance", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.FinishVariance, proxyContext);
			break;
		case "FinishVarianceMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishVarianceMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.FinishVarianceMilliseconds, proxyContext);
			break;
		case "FinishVarianceTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishVarianceTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.FinishVarianceTimeSpan, proxyContext);
			break;
		case "FixedCostAccrual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FixedCostAccrual", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, task.FixedCostAccrual, proxyContext);
			break;
		case "FreeSlack":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FreeSlack", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.FreeSlack, proxyContext);
			break;
		case "FreeSlackMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FreeSlackMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.FreeSlackMilliseconds, proxyContext);
			break;
		case "FreeSlackTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FreeSlackTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.FreeSlackTimeSpan, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, task.Id, proxyContext);
			break;
		case "IgnoreResourceCalendar":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IgnoreResourceCalendar", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IgnoreResourceCalendar, proxyContext);
			break;
		case "IsCritical":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsCritical", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsCritical, proxyContext);
			break;
		case "IsDurationEstimate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsDurationEstimate", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsDurationEstimate, proxyContext);
			break;
		case "IsExternalTask":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsExternalTask", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsExternalTask, proxyContext);
			break;
		case "IsOverAllocated":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsOverAllocated", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsOverAllocated, proxyContext);
			break;
		case "IsRecurring":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsRecurring", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsRecurring, proxyContext);
			break;
		case "IsRecurringSummary":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsRecurringSummary", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsRecurringSummary, proxyContext);
			break;
		case "IsRolledUp":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsRolledUp", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsRolledUp, proxyContext);
			break;
		case "IsSubProject":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSubProject", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsSubProject, proxyContext);
			break;
		case "IsSubProjectReadOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSubProjectReadOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsSubProjectReadOnly, proxyContext);
			break;
		case "IsSubProjectScheduledFromFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSubProjectScheduledFromFinish", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsSubProjectScheduledFromFinish, proxyContext);
			break;
		case "IsSummary":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSummary", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, task.IsSummary, proxyContext);
			break;
		case "LatestFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LatestFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.LatestFinish, proxyContext);
			break;
		case "LatestStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LatestStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.LatestStart, proxyContext);
			break;
		case "LevelingDelay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LevelingDelay", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.LevelingDelay, proxyContext);
			break;
		case "LevelingDelayMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LevelingDelayMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.LevelingDelayMilliseconds, proxyContext);
			break;
		case "LevelingDelayTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LevelingDelayTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.LevelingDelayTimeSpan, proxyContext);
			break;
		case "Modified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Modified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.Modified, proxyContext);
			break;
		case "Notes":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Notes", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.Notes, proxyContext);
			break;
		case "OutlinePosition":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OutlinePosition", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.OutlinePosition, proxyContext);
			break;
		case "OvertimeCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.OvertimeCost, proxyContext);
			break;
		case "OvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.OvertimeWork, proxyContext);
			break;
		case "OvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.OvertimeWorkMilliseconds, proxyContext);
			break;
		case "OvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.OvertimeWorkTimeSpan, proxyContext);
			break;
		case "PercentWorkComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.PercentWorkComplete, proxyContext);
			break;
		case "PreLevelingFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PreLevelingFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.PreLevelingFinish, proxyContext);
			break;
		case "PreLevelingStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PreLevelingStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.PreLevelingStart, proxyContext);
			break;
		case "RegularWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.RegularWork, proxyContext);
			break;
		case "RegularWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.RegularWorkMilliseconds, proxyContext);
			break;
		case "RegularWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.RegularWorkTimeSpan, proxyContext);
			break;
		case "RemainingCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.RemainingCost, proxyContext);
			break;
		case "RemainingOvertimeCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.RemainingOvertimeCost, proxyContext);
			break;
		case "RemainingOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.RemainingOvertimeWork, proxyContext);
			break;
		case "RemainingOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.RemainingOvertimeWorkMilliseconds, proxyContext);
			break;
		case "RemainingOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.RemainingOvertimeWorkTimeSpan, proxyContext);
			break;
		case "RemainingWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.RemainingWork, proxyContext);
			break;
		case "RemainingWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.RemainingWorkMilliseconds, proxyContext);
			break;
		case "RemainingWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.RemainingWorkTimeSpan, proxyContext);
			break;
		case "Resume":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Resume", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.Resume, proxyContext);
			break;
		case "ScheduleCostVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduleCostVariance", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.ScheduleCostVariance, proxyContext);
			break;
		case "ScheduledDuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduledDuration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.ScheduledDuration, proxyContext);
			break;
		case "ScheduledDurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduledDurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.ScheduledDurationMilliseconds, proxyContext);
			break;
		case "ScheduledDurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduledDurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.ScheduledDurationTimeSpan, proxyContext);
			break;
		case "ScheduledFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduledFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.ScheduledFinish, proxyContext);
			break;
		case "ScheduledStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduledStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.ScheduledStart, proxyContext);
			break;
		case "SchedulePerformanceIndex":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SchedulePerformanceIndex", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.SchedulePerformanceIndex, proxyContext);
			break;
		case "ScheduleVariancePercentage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduleVariancePercentage", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.ScheduleVariancePercentage, proxyContext);
			break;
		case "StartSlack":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartSlack", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.StartSlack, proxyContext);
			break;
		case "StartSlackMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartSlackMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.StartSlackMilliseconds, proxyContext);
			break;
		case "StartSlackTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartSlackTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.StartSlackTimeSpan, proxyContext);
			break;
		case "StartVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartVariance", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.StartVariance, proxyContext);
			break;
		case "StartVarianceMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartVarianceMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.StartVarianceMilliseconds, proxyContext);
			break;
		case "StartVarianceTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartVarianceTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.StartVarianceTimeSpan, proxyContext);
			break;
		case "Stop":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Stop", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, task.Stop, proxyContext);
			break;
		case "SubProject":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SubProject", proxyContext);
			flag = true;
			WriteQueryResult(writer, task.SubProject, field.ObjectQuery, proxyContext);
			break;
		case "ToCompletePerformanceIndex":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ToCompletePerformanceIndex", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, task.ToCompletePerformanceIndex, proxyContext);
			break;
		case "TotalSlack":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalSlack", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.TotalSlack, proxyContext);
			break;
		case "TotalSlackMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalSlackMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.TotalSlackMilliseconds, proxyContext);
			break;
		case "TotalSlackTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalSlackTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.TotalSlackTimeSpan, proxyContext);
			break;
		case "WorkBreakdownStructure":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkBreakdownStructure", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.WorkBreakdownStructure, proxyContext);
			break;
		case "WorkVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkVariance", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, task.WorkVariance, proxyContext);
			break;
		case "WorkVarianceMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkVarianceMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, task.WorkVarianceMilliseconds, proxyContext);
			break;
		case "WorkVarianceTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkVarianceTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, task.WorkVarianceTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is Task task)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualCostWorkPerformed", proxyContext);
			writer.WriteName("ActualCostWorkPerformed");
			proxyContext.BeginPerformanceMarker("ActualCostWorkPerformed");
			DataConverter.WriteDouble(writer, task.ActualCostWorkPerformed, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCostWorkPerformed");
			CheckBlockedGetProperty("ActualDuration", proxyContext);
			writer.WriteName("ActualDuration");
			proxyContext.BeginPerformanceMarker("ActualDuration");
			DataConverter.WriteString(writer, task.ActualDuration, proxyContext);
			proxyContext.EndPerformanceMarker("ActualDuration");
			CheckBlockedGetProperty("ActualDurationMilliseconds", proxyContext);
			writer.WriteName("ActualDurationMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualDurationMilliseconds");
			DataConverter.WriteInt32(writer, task.ActualDurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualDurationMilliseconds");
			CheckBlockedGetProperty("ActualDurationTimeSpan", proxyContext);
			writer.WriteName("ActualDurationTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualDurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.ActualDurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualDurationTimeSpan");
			CheckBlockedGetProperty("ActualOvertimeCost", proxyContext);
			writer.WriteName("ActualOvertimeCost");
			proxyContext.BeginPerformanceMarker("ActualOvertimeCost");
			DataConverter.WriteDouble(writer, task.ActualOvertimeCost, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeCost");
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			writer.WriteName("ActualOvertimeWork");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWork");
			DataConverter.WriteString(writer, task.ActualOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWork");
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("ActualOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, task.ActualOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("ActualOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.ActualOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("BaselineCost", proxyContext);
			writer.WriteName("BaselineCost");
			proxyContext.BeginPerformanceMarker("BaselineCost");
			DataConverter.WriteDouble(writer, task.BaselineCost, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineCost");
			CheckBlockedGetProperty("BaselineDuration", proxyContext);
			writer.WriteName("BaselineDuration");
			proxyContext.BeginPerformanceMarker("BaselineDuration");
			DataConverter.WriteString(writer, task.BaselineDuration, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineDuration");
			CheckBlockedGetProperty("BaselineDurationMilliseconds", proxyContext);
			writer.WriteName("BaselineDurationMilliseconds");
			proxyContext.BeginPerformanceMarker("BaselineDurationMilliseconds");
			DataConverter.WriteInt32(writer, task.BaselineDurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineDurationMilliseconds");
			CheckBlockedGetProperty("BaselineDurationTimeSpan", proxyContext);
			writer.WriteName("BaselineDurationTimeSpan");
			proxyContext.BeginPerformanceMarker("BaselineDurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.BaselineDurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineDurationTimeSpan");
			CheckBlockedGetProperty("BaselineFinish", proxyContext);
			writer.WriteName("BaselineFinish");
			proxyContext.BeginPerformanceMarker("BaselineFinish");
			DataConverter.WriteDateTime(writer, task.BaselineFinish, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineFinish");
			CheckBlockedGetProperty("BaselineStart", proxyContext);
			writer.WriteName("BaselineStart");
			proxyContext.BeginPerformanceMarker("BaselineStart");
			DataConverter.WriteDateTime(writer, task.BaselineStart, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineStart");
			CheckBlockedGetProperty("BaselineWork", proxyContext);
			writer.WriteName("BaselineWork");
			proxyContext.BeginPerformanceMarker("BaselineWork");
			DataConverter.WriteString(writer, task.BaselineWork, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineWork");
			CheckBlockedGetProperty("BaselineWorkMilliseconds", proxyContext);
			writer.WriteName("BaselineWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("BaselineWorkMilliseconds");
			DataConverter.WriteInt32(writer, task.BaselineWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineWorkMilliseconds");
			CheckBlockedGetProperty("BaselineWorkTimeSpan", proxyContext);
			writer.WriteName("BaselineWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("BaselineWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.BaselineWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineWorkTimeSpan");
			CheckBlockedGetProperty("BudgetCost", proxyContext);
			writer.WriteName("BudgetCost");
			proxyContext.BeginPerformanceMarker("BudgetCost");
			DataConverter.WriteDouble(writer, task.BudgetCost, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetCost");
			CheckBlockedGetProperty("BudgetedCostWorkPerformed", proxyContext);
			writer.WriteName("BudgetedCostWorkPerformed");
			proxyContext.BeginPerformanceMarker("BudgetedCostWorkPerformed");
			DataConverter.WriteDouble(writer, task.BudgetedCostWorkPerformed, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedCostWorkPerformed");
			CheckBlockedGetProperty("BudgetedCostWorkScheduled", proxyContext);
			writer.WriteName("BudgetedCostWorkScheduled");
			proxyContext.BeginPerformanceMarker("BudgetedCostWorkScheduled");
			DataConverter.WriteDouble(writer, task.BudgetedCostWorkScheduled, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedCostWorkScheduled");
			CheckBlockedGetProperty("Contact", proxyContext);
			writer.WriteName("Contact");
			proxyContext.BeginPerformanceMarker("Contact");
			DataConverter.WriteString(writer, task.Contact, proxyContext);
			proxyContext.EndPerformanceMarker("Contact");
			CheckBlockedGetProperty("CostPerformanceIndex", proxyContext);
			writer.WriteName("CostPerformanceIndex");
			proxyContext.BeginPerformanceMarker("CostPerformanceIndex");
			DataConverter.WriteDouble(writer, task.CostPerformanceIndex, proxyContext);
			proxyContext.EndPerformanceMarker("CostPerformanceIndex");
			CheckBlockedGetProperty("CostVariance", proxyContext);
			writer.WriteName("CostVariance");
			proxyContext.BeginPerformanceMarker("CostVariance");
			DataConverter.WriteDouble(writer, task.CostVariance, proxyContext);
			proxyContext.EndPerformanceMarker("CostVariance");
			CheckBlockedGetProperty("CostVarianceAtCompletion", proxyContext);
			writer.WriteName("CostVarianceAtCompletion");
			proxyContext.BeginPerformanceMarker("CostVarianceAtCompletion");
			DataConverter.WriteDouble(writer, task.CostVarianceAtCompletion, proxyContext);
			proxyContext.EndPerformanceMarker("CostVarianceAtCompletion");
			CheckBlockedGetProperty("CostVariancePercentage", proxyContext);
			writer.WriteName("CostVariancePercentage");
			proxyContext.BeginPerformanceMarker("CostVariancePercentage");
			DataConverter.WriteInt32(writer, task.CostVariancePercentage, proxyContext);
			proxyContext.EndPerformanceMarker("CostVariancePercentage");
			CheckBlockedGetProperty("Created", proxyContext);
			writer.WriteName("Created");
			proxyContext.BeginPerformanceMarker("Created");
			DataConverter.WriteDateTime(writer, task.Created, proxyContext);
			proxyContext.EndPerformanceMarker("Created");
			CheckBlockedGetProperty("CurrentCostVariance", proxyContext);
			writer.WriteName("CurrentCostVariance");
			proxyContext.BeginPerformanceMarker("CurrentCostVariance");
			DataConverter.WriteDouble(writer, task.CurrentCostVariance, proxyContext);
			proxyContext.EndPerformanceMarker("CurrentCostVariance");
			CheckBlockedGetProperty("DurationVariance", proxyContext);
			writer.WriteName("DurationVariance");
			proxyContext.BeginPerformanceMarker("DurationVariance");
			DataConverter.WriteString(writer, task.DurationVariance, proxyContext);
			proxyContext.EndPerformanceMarker("DurationVariance");
			CheckBlockedGetProperty("DurationVarianceMilliseconds", proxyContext);
			writer.WriteName("DurationVarianceMilliseconds");
			proxyContext.BeginPerformanceMarker("DurationVarianceMilliseconds");
			DataConverter.WriteInt32(writer, task.DurationVarianceMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("DurationVarianceMilliseconds");
			CheckBlockedGetProperty("DurationVarianceTimeSpan", proxyContext);
			writer.WriteName("DurationVarianceTimeSpan");
			proxyContext.BeginPerformanceMarker("DurationVarianceTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.DurationVarianceTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("DurationVarianceTimeSpan");
			CheckBlockedGetProperty("EarliestFinish", proxyContext);
			writer.WriteName("EarliestFinish");
			proxyContext.BeginPerformanceMarker("EarliestFinish");
			DataConverter.WriteDateTime(writer, task.EarliestFinish, proxyContext);
			proxyContext.EndPerformanceMarker("EarliestFinish");
			CheckBlockedGetProperty("EarliestStart", proxyContext);
			writer.WriteName("EarliestStart");
			proxyContext.BeginPerformanceMarker("EarliestStart");
			DataConverter.WriteDateTime(writer, task.EarliestStart, proxyContext);
			proxyContext.EndPerformanceMarker("EarliestStart");
			CheckBlockedGetProperty("EstimateAtCompletion", proxyContext);
			writer.WriteName("EstimateAtCompletion");
			proxyContext.BeginPerformanceMarker("EstimateAtCompletion");
			DataConverter.WriteDouble(writer, task.EstimateAtCompletion, proxyContext);
			proxyContext.EndPerformanceMarker("EstimateAtCompletion");
			CheckBlockedGetProperty("ExternalProjectUid", proxyContext);
			writer.WriteName("ExternalProjectUid");
			proxyContext.BeginPerformanceMarker("ExternalProjectUid");
			DataConverter.WriteGuid(writer, task.ExternalProjectUid, proxyContext);
			proxyContext.EndPerformanceMarker("ExternalProjectUid");
			CheckBlockedGetProperty("ExternalTaskUid", proxyContext);
			writer.WriteName("ExternalTaskUid");
			proxyContext.BeginPerformanceMarker("ExternalTaskUid");
			DataConverter.WriteGuid(writer, task.ExternalTaskUid, proxyContext);
			proxyContext.EndPerformanceMarker("ExternalTaskUid");
			CheckBlockedGetProperty("FinishSlack", proxyContext);
			writer.WriteName("FinishSlack");
			proxyContext.BeginPerformanceMarker("FinishSlack");
			DataConverter.WriteString(writer, task.FinishSlack, proxyContext);
			proxyContext.EndPerformanceMarker("FinishSlack");
			CheckBlockedGetProperty("FinishSlackMilliseconds", proxyContext);
			writer.WriteName("FinishSlackMilliseconds");
			proxyContext.BeginPerformanceMarker("FinishSlackMilliseconds");
			DataConverter.WriteInt32(writer, task.FinishSlackMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("FinishSlackMilliseconds");
			CheckBlockedGetProperty("FinishSlackTimeSpan", proxyContext);
			writer.WriteName("FinishSlackTimeSpan");
			proxyContext.BeginPerformanceMarker("FinishSlackTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.FinishSlackTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("FinishSlackTimeSpan");
			CheckBlockedGetProperty("FinishVariance", proxyContext);
			writer.WriteName("FinishVariance");
			proxyContext.BeginPerformanceMarker("FinishVariance");
			DataConverter.WriteString(writer, task.FinishVariance, proxyContext);
			proxyContext.EndPerformanceMarker("FinishVariance");
			CheckBlockedGetProperty("FinishVarianceMilliseconds", proxyContext);
			writer.WriteName("FinishVarianceMilliseconds");
			proxyContext.BeginPerformanceMarker("FinishVarianceMilliseconds");
			DataConverter.WriteInt32(writer, task.FinishVarianceMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("FinishVarianceMilliseconds");
			CheckBlockedGetProperty("FinishVarianceTimeSpan", proxyContext);
			writer.WriteName("FinishVarianceTimeSpan");
			proxyContext.BeginPerformanceMarker("FinishVarianceTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.FinishVarianceTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("FinishVarianceTimeSpan");
			CheckBlockedGetProperty("FixedCostAccrual", proxyContext);
			writer.WriteName("FixedCostAccrual");
			proxyContext.BeginPerformanceMarker("FixedCostAccrual");
			DataConverter.WriteEnum(writer, task.FixedCostAccrual, proxyContext);
			proxyContext.EndPerformanceMarker("FixedCostAccrual");
			CheckBlockedGetProperty("FreeSlack", proxyContext);
			writer.WriteName("FreeSlack");
			proxyContext.BeginPerformanceMarker("FreeSlack");
			DataConverter.WriteString(writer, task.FreeSlack, proxyContext);
			proxyContext.EndPerformanceMarker("FreeSlack");
			CheckBlockedGetProperty("FreeSlackMilliseconds", proxyContext);
			writer.WriteName("FreeSlackMilliseconds");
			proxyContext.BeginPerformanceMarker("FreeSlackMilliseconds");
			DataConverter.WriteInt32(writer, task.FreeSlackMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("FreeSlackMilliseconds");
			CheckBlockedGetProperty("FreeSlackTimeSpan", proxyContext);
			writer.WriteName("FreeSlackTimeSpan");
			proxyContext.BeginPerformanceMarker("FreeSlackTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.FreeSlackTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("FreeSlackTimeSpan");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, task.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IgnoreResourceCalendar", proxyContext);
			writer.WriteName("IgnoreResourceCalendar");
			proxyContext.BeginPerformanceMarker("IgnoreResourceCalendar");
			DataConverter.WriteBoolean(writer, task.IgnoreResourceCalendar, proxyContext);
			proxyContext.EndPerformanceMarker("IgnoreResourceCalendar");
			CheckBlockedGetProperty("IsCritical", proxyContext);
			writer.WriteName("IsCritical");
			proxyContext.BeginPerformanceMarker("IsCritical");
			DataConverter.WriteBoolean(writer, task.IsCritical, proxyContext);
			proxyContext.EndPerformanceMarker("IsCritical");
			CheckBlockedGetProperty("IsDurationEstimate", proxyContext);
			writer.WriteName("IsDurationEstimate");
			proxyContext.BeginPerformanceMarker("IsDurationEstimate");
			DataConverter.WriteBoolean(writer, task.IsDurationEstimate, proxyContext);
			proxyContext.EndPerformanceMarker("IsDurationEstimate");
			CheckBlockedGetProperty("IsExternalTask", proxyContext);
			writer.WriteName("IsExternalTask");
			proxyContext.BeginPerformanceMarker("IsExternalTask");
			DataConverter.WriteBoolean(writer, task.IsExternalTask, proxyContext);
			proxyContext.EndPerformanceMarker("IsExternalTask");
			CheckBlockedGetProperty("IsOverAllocated", proxyContext);
			writer.WriteName("IsOverAllocated");
			proxyContext.BeginPerformanceMarker("IsOverAllocated");
			DataConverter.WriteBoolean(writer, task.IsOverAllocated, proxyContext);
			proxyContext.EndPerformanceMarker("IsOverAllocated");
			CheckBlockedGetProperty("IsRecurring", proxyContext);
			writer.WriteName("IsRecurring");
			proxyContext.BeginPerformanceMarker("IsRecurring");
			DataConverter.WriteBoolean(writer, task.IsRecurring, proxyContext);
			proxyContext.EndPerformanceMarker("IsRecurring");
			CheckBlockedGetProperty("IsRecurringSummary", proxyContext);
			writer.WriteName("IsRecurringSummary");
			proxyContext.BeginPerformanceMarker("IsRecurringSummary");
			DataConverter.WriteBoolean(writer, task.IsRecurringSummary, proxyContext);
			proxyContext.EndPerformanceMarker("IsRecurringSummary");
			CheckBlockedGetProperty("IsRolledUp", proxyContext);
			writer.WriteName("IsRolledUp");
			proxyContext.BeginPerformanceMarker("IsRolledUp");
			DataConverter.WriteBoolean(writer, task.IsRolledUp, proxyContext);
			proxyContext.EndPerformanceMarker("IsRolledUp");
			CheckBlockedGetProperty("IsSubProject", proxyContext);
			writer.WriteName("IsSubProject");
			proxyContext.BeginPerformanceMarker("IsSubProject");
			DataConverter.WriteBoolean(writer, task.IsSubProject, proxyContext);
			proxyContext.EndPerformanceMarker("IsSubProject");
			CheckBlockedGetProperty("IsSubProjectReadOnly", proxyContext);
			writer.WriteName("IsSubProjectReadOnly");
			proxyContext.BeginPerformanceMarker("IsSubProjectReadOnly");
			DataConverter.WriteBoolean(writer, task.IsSubProjectReadOnly, proxyContext);
			proxyContext.EndPerformanceMarker("IsSubProjectReadOnly");
			CheckBlockedGetProperty("IsSubProjectScheduledFromFinish", proxyContext);
			writer.WriteName("IsSubProjectScheduledFromFinish");
			proxyContext.BeginPerformanceMarker("IsSubProjectScheduledFromFinish");
			DataConverter.WriteBoolean(writer, task.IsSubProjectScheduledFromFinish, proxyContext);
			proxyContext.EndPerformanceMarker("IsSubProjectScheduledFromFinish");
			CheckBlockedGetProperty("IsSummary", proxyContext);
			writer.WriteName("IsSummary");
			proxyContext.BeginPerformanceMarker("IsSummary");
			DataConverter.WriteBoolean(writer, task.IsSummary, proxyContext);
			proxyContext.EndPerformanceMarker("IsSummary");
			CheckBlockedGetProperty("LatestFinish", proxyContext);
			writer.WriteName("LatestFinish");
			proxyContext.BeginPerformanceMarker("LatestFinish");
			DataConverter.WriteDateTime(writer, task.LatestFinish, proxyContext);
			proxyContext.EndPerformanceMarker("LatestFinish");
			CheckBlockedGetProperty("LatestStart", proxyContext);
			writer.WriteName("LatestStart");
			proxyContext.BeginPerformanceMarker("LatestStart");
			DataConverter.WriteDateTime(writer, task.LatestStart, proxyContext);
			proxyContext.EndPerformanceMarker("LatestStart");
			CheckBlockedGetProperty("LevelingDelay", proxyContext);
			writer.WriteName("LevelingDelay");
			proxyContext.BeginPerformanceMarker("LevelingDelay");
			DataConverter.WriteString(writer, task.LevelingDelay, proxyContext);
			proxyContext.EndPerformanceMarker("LevelingDelay");
			CheckBlockedGetProperty("LevelingDelayMilliseconds", proxyContext);
			writer.WriteName("LevelingDelayMilliseconds");
			proxyContext.BeginPerformanceMarker("LevelingDelayMilliseconds");
			DataConverter.WriteInt32(writer, task.LevelingDelayMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("LevelingDelayMilliseconds");
			CheckBlockedGetProperty("LevelingDelayTimeSpan", proxyContext);
			writer.WriteName("LevelingDelayTimeSpan");
			proxyContext.BeginPerformanceMarker("LevelingDelayTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.LevelingDelayTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("LevelingDelayTimeSpan");
			CheckBlockedGetProperty("Modified", proxyContext);
			writer.WriteName("Modified");
			proxyContext.BeginPerformanceMarker("Modified");
			DataConverter.WriteDateTime(writer, task.Modified, proxyContext);
			proxyContext.EndPerformanceMarker("Modified");
			CheckBlockedGetProperty("Notes", proxyContext);
			writer.WriteName("Notes");
			proxyContext.BeginPerformanceMarker("Notes");
			DataConverter.WriteString(writer, task.Notes, proxyContext);
			proxyContext.EndPerformanceMarker("Notes");
			CheckBlockedGetProperty("OutlinePosition", proxyContext);
			writer.WriteName("OutlinePosition");
			proxyContext.BeginPerformanceMarker("OutlinePosition");
			DataConverter.WriteString(writer, task.OutlinePosition, proxyContext);
			proxyContext.EndPerformanceMarker("OutlinePosition");
			CheckBlockedGetProperty("OvertimeCost", proxyContext);
			writer.WriteName("OvertimeCost");
			proxyContext.BeginPerformanceMarker("OvertimeCost");
			DataConverter.WriteDouble(writer, task.OvertimeCost, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeCost");
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			writer.WriteName("OvertimeWork");
			proxyContext.BeginPerformanceMarker("OvertimeWork");
			DataConverter.WriteString(writer, task.OvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWork");
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("OvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("OvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, task.OvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWorkMilliseconds");
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("OvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("OvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.OvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWorkTimeSpan");
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			writer.WriteName("PercentWorkComplete");
			proxyContext.BeginPerformanceMarker("PercentWorkComplete");
			DataConverter.WriteInt32(writer, task.PercentWorkComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentWorkComplete");
			CheckBlockedGetProperty("PreLevelingFinish", proxyContext);
			writer.WriteName("PreLevelingFinish");
			proxyContext.BeginPerformanceMarker("PreLevelingFinish");
			DataConverter.WriteDateTime(writer, task.PreLevelingFinish, proxyContext);
			proxyContext.EndPerformanceMarker("PreLevelingFinish");
			CheckBlockedGetProperty("PreLevelingStart", proxyContext);
			writer.WriteName("PreLevelingStart");
			proxyContext.BeginPerformanceMarker("PreLevelingStart");
			DataConverter.WriteDateTime(writer, task.PreLevelingStart, proxyContext);
			proxyContext.EndPerformanceMarker("PreLevelingStart");
			CheckBlockedGetProperty("RegularWork", proxyContext);
			writer.WriteName("RegularWork");
			proxyContext.BeginPerformanceMarker("RegularWork");
			DataConverter.WriteString(writer, task.RegularWork, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWork");
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			writer.WriteName("RegularWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RegularWorkMilliseconds");
			DataConverter.WriteInt32(writer, task.RegularWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkMilliseconds");
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			writer.WriteName("RegularWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RegularWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.RegularWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkTimeSpan");
			CheckBlockedGetProperty("RemainingCost", proxyContext);
			writer.WriteName("RemainingCost");
			proxyContext.BeginPerformanceMarker("RemainingCost");
			DataConverter.WriteDouble(writer, task.RemainingCost, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingCost");
			CheckBlockedGetProperty("RemainingOvertimeCost", proxyContext);
			writer.WriteName("RemainingOvertimeCost");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeCost");
			DataConverter.WriteDouble(writer, task.RemainingOvertimeCost, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeCost");
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			writer.WriteName("RemainingOvertimeWork");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWork");
			DataConverter.WriteString(writer, task.RemainingOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWork");
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("RemainingOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, task.RemainingOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("RemainingOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.RemainingOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			writer.WriteName("RemainingWork");
			proxyContext.BeginPerformanceMarker("RemainingWork");
			DataConverter.WriteString(writer, task.RemainingWork, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWork");
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			writer.WriteName("RemainingWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingWorkMilliseconds");
			DataConverter.WriteInt32(writer, task.RemainingWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkMilliseconds");
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			writer.WriteName("RemainingWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.RemainingWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkTimeSpan");
			CheckBlockedGetProperty("Resume", proxyContext);
			writer.WriteName("Resume");
			proxyContext.BeginPerformanceMarker("Resume");
			DataConverter.WriteDateTime(writer, task.Resume, proxyContext);
			proxyContext.EndPerformanceMarker("Resume");
			CheckBlockedGetProperty("ScheduleCostVariance", proxyContext);
			writer.WriteName("ScheduleCostVariance");
			proxyContext.BeginPerformanceMarker("ScheduleCostVariance");
			DataConverter.WriteDouble(writer, task.ScheduleCostVariance, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduleCostVariance");
			CheckBlockedGetProperty("ScheduledDuration", proxyContext);
			writer.WriteName("ScheduledDuration");
			proxyContext.BeginPerformanceMarker("ScheduledDuration");
			DataConverter.WriteString(writer, task.ScheduledDuration, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduledDuration");
			CheckBlockedGetProperty("ScheduledDurationMilliseconds", proxyContext);
			writer.WriteName("ScheduledDurationMilliseconds");
			proxyContext.BeginPerformanceMarker("ScheduledDurationMilliseconds");
			DataConverter.WriteInt32(writer, task.ScheduledDurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduledDurationMilliseconds");
			CheckBlockedGetProperty("ScheduledDurationTimeSpan", proxyContext);
			writer.WriteName("ScheduledDurationTimeSpan");
			proxyContext.BeginPerformanceMarker("ScheduledDurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.ScheduledDurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduledDurationTimeSpan");
			CheckBlockedGetProperty("ScheduledFinish", proxyContext);
			writer.WriteName("ScheduledFinish");
			proxyContext.BeginPerformanceMarker("ScheduledFinish");
			DataConverter.WriteDateTime(writer, task.ScheduledFinish, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduledFinish");
			CheckBlockedGetProperty("ScheduledStart", proxyContext);
			writer.WriteName("ScheduledStart");
			proxyContext.BeginPerformanceMarker("ScheduledStart");
			DataConverter.WriteDateTime(writer, task.ScheduledStart, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduledStart");
			CheckBlockedGetProperty("SchedulePerformanceIndex", proxyContext);
			writer.WriteName("SchedulePerformanceIndex");
			proxyContext.BeginPerformanceMarker("SchedulePerformanceIndex");
			DataConverter.WriteDouble(writer, task.SchedulePerformanceIndex, proxyContext);
			proxyContext.EndPerformanceMarker("SchedulePerformanceIndex");
			CheckBlockedGetProperty("ScheduleVariancePercentage", proxyContext);
			writer.WriteName("ScheduleVariancePercentage");
			proxyContext.BeginPerformanceMarker("ScheduleVariancePercentage");
			DataConverter.WriteInt32(writer, task.ScheduleVariancePercentage, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduleVariancePercentage");
			CheckBlockedGetProperty("StartSlack", proxyContext);
			writer.WriteName("StartSlack");
			proxyContext.BeginPerformanceMarker("StartSlack");
			DataConverter.WriteString(writer, task.StartSlack, proxyContext);
			proxyContext.EndPerformanceMarker("StartSlack");
			CheckBlockedGetProperty("StartSlackMilliseconds", proxyContext);
			writer.WriteName("StartSlackMilliseconds");
			proxyContext.BeginPerformanceMarker("StartSlackMilliseconds");
			DataConverter.WriteInt32(writer, task.StartSlackMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("StartSlackMilliseconds");
			CheckBlockedGetProperty("StartSlackTimeSpan", proxyContext);
			writer.WriteName("StartSlackTimeSpan");
			proxyContext.BeginPerformanceMarker("StartSlackTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.StartSlackTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("StartSlackTimeSpan");
			CheckBlockedGetProperty("StartVariance", proxyContext);
			writer.WriteName("StartVariance");
			proxyContext.BeginPerformanceMarker("StartVariance");
			DataConverter.WriteString(writer, task.StartVariance, proxyContext);
			proxyContext.EndPerformanceMarker("StartVariance");
			CheckBlockedGetProperty("StartVarianceMilliseconds", proxyContext);
			writer.WriteName("StartVarianceMilliseconds");
			proxyContext.BeginPerformanceMarker("StartVarianceMilliseconds");
			DataConverter.WriteInt32(writer, task.StartVarianceMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("StartVarianceMilliseconds");
			CheckBlockedGetProperty("StartVarianceTimeSpan", proxyContext);
			writer.WriteName("StartVarianceTimeSpan");
			proxyContext.BeginPerformanceMarker("StartVarianceTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.StartVarianceTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("StartVarianceTimeSpan");
			CheckBlockedGetProperty("Stop", proxyContext);
			writer.WriteName("Stop");
			proxyContext.BeginPerformanceMarker("Stop");
			DataConverter.WriteDateTime(writer, task.Stop, proxyContext);
			proxyContext.EndPerformanceMarker("Stop");
			CheckBlockedGetProperty("ToCompletePerformanceIndex", proxyContext);
			writer.WriteName("ToCompletePerformanceIndex");
			proxyContext.BeginPerformanceMarker("ToCompletePerformanceIndex");
			DataConverter.WriteDouble(writer, task.ToCompletePerformanceIndex, proxyContext);
			proxyContext.EndPerformanceMarker("ToCompletePerformanceIndex");
			CheckBlockedGetProperty("TotalSlack", proxyContext);
			writer.WriteName("TotalSlack");
			proxyContext.BeginPerformanceMarker("TotalSlack");
			DataConverter.WriteString(writer, task.TotalSlack, proxyContext);
			proxyContext.EndPerformanceMarker("TotalSlack");
			CheckBlockedGetProperty("TotalSlackMilliseconds", proxyContext);
			writer.WriteName("TotalSlackMilliseconds");
			proxyContext.BeginPerformanceMarker("TotalSlackMilliseconds");
			DataConverter.WriteInt32(writer, task.TotalSlackMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("TotalSlackMilliseconds");
			CheckBlockedGetProperty("TotalSlackTimeSpan", proxyContext);
			writer.WriteName("TotalSlackTimeSpan");
			proxyContext.BeginPerformanceMarker("TotalSlackTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.TotalSlackTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("TotalSlackTimeSpan");
			CheckBlockedGetProperty("WorkBreakdownStructure", proxyContext);
			writer.WriteName("WorkBreakdownStructure");
			proxyContext.BeginPerformanceMarker("WorkBreakdownStructure");
			DataConverter.WriteString(writer, task.WorkBreakdownStructure, proxyContext);
			proxyContext.EndPerformanceMarker("WorkBreakdownStructure");
			CheckBlockedGetProperty("WorkVariance", proxyContext);
			writer.WriteName("WorkVariance");
			proxyContext.BeginPerformanceMarker("WorkVariance");
			DataConverter.WriteString(writer, task.WorkVariance, proxyContext);
			proxyContext.EndPerformanceMarker("WorkVariance");
			CheckBlockedGetProperty("WorkVarianceMilliseconds", proxyContext);
			writer.WriteName("WorkVarianceMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkVarianceMilliseconds");
			DataConverter.WriteInt32(writer, task.WorkVarianceMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkVarianceMilliseconds");
			CheckBlockedGetProperty("WorkVarianceTimeSpan", proxyContext);
			writer.WriteName("WorkVarianceTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkVarianceTimeSpan");
			DataConverter.WriteTimeSpan(writer, task.WorkVarianceTimeSpan, proxyContext);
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
			Name = "ActualDuration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActualDuration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualDurationMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ActualDurationMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualDurationTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "ActualDurationTimeSpan",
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
			Name = "BaselineDuration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BaselineDuration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaselineDurationMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "BaselineDurationMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaselineDurationTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "BaselineDurationTimeSpan",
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
			Name = "BudgetCost",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "BudgetCost",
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
			Name = "Contact",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Contact",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CostPerformanceIndex",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "CostPerformanceIndex",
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
			Name = "CostVariancePercentage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "CostVariancePercentage",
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
			Name = "DurationVariance",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DurationVariance",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DurationVarianceMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "DurationVarianceMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DurationVarianceTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "DurationVarianceTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EarliestFinish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "EarliestFinish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EarliestStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "EarliestStart",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EstimateAtCompletion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "EstimateAtCompletion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExternalProjectUid",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ExternalProjectUid",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExternalTaskUid",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ExternalTaskUid",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FinishSlack",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FinishSlack",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FinishSlackMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "FinishSlackMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FinishSlackTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "FinishSlackTimeSpan",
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
			Name = "FixedCostAccrual",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(FixedCostAccrual),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = FixedCostAccrual.NotSpecified,
			OriginalName = "FixedCostAccrual",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FreeSlack",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FreeSlack",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FreeSlackMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "FreeSlackMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FreeSlackTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "FreeSlackTimeSpan",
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
			Name = "IgnoreResourceCalendar",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IgnoreResourceCalendar",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsCritical",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsCritical",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsDurationEstimate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDurationEstimate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsExternalTask",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsExternalTask",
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
			Name = "IsRecurring",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsRecurring",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsRecurringSummary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsRecurringSummary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsRolledUp",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsRolledUp",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSubProject",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSubProject",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSubProjectReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSubProjectReadOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSubProjectScheduledFromFinish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSubProjectScheduledFromFinish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSummary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSummary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LatestFinish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LatestFinish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LatestStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LatestStart",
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
			Name = "OutlinePosition",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OutlinePosition",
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
			Name = "PreLevelingFinish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "PreLevelingFinish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PreLevelingStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "PreLevelingStart",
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
			Name = "ScheduledDuration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ScheduledDuration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ScheduledDurationMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ScheduledDurationMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ScheduledDurationTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "ScheduledDurationTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ScheduledFinish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ScheduledFinish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ScheduledStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ScheduledStart",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SchedulePerformanceIndex",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "SchedulePerformanceIndex",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ScheduleVariancePercentage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ScheduleVariancePercentage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartSlack",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StartSlack",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartSlackMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "StartSlackMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartSlackTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "StartSlackTimeSpan",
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
			Name = "SubProject",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedProject),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SubProject",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ToCompletePerformanceIndex",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "ToCompletePerformanceIndex",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalSlack",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TotalSlack",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalSlackMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "TotalSlackMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalSlackTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "TotalSlackTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkBreakdownStructure",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkBreakdownStructure",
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
