using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ProjectResource), TargetTypeId = "{2faf36df-9f78-4e6a-8438-d01689d9600d}")]
internal class ProjectResourceServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[62]
	{
		"ActualCost", "ActualCostWorkPerformed", "ActualCostWorkPerformedMilliseconds", "ActualCostWorkPerformedTimeSpan", "ActualOvertimeCost", "ActualOvertimeWork", "ActualOvertimeWorkMilliseconds", "ActualOvertimeWorkTimeSpan", "ActualWork", "ActualWorkMilliseconds",
		"ActualWorkTimeSpan", "AvailableFrom", "AvailableTo", "BaselineCost", "BaselineWork", "BaselineWorkMilliseconds", "BaselineWorkTimeSpan", "BudetCostWorkPerformed", "BudgetedCost", "BudgetedCostWorkScheduled",
		"BudgetedWork", "BudgetedWorkMilliseconds", "BudgetedWorkTimeSpan", "Cost", "CostVariance", "CostVarianceAtCompletion", "Created", "CurrentCostVariance", "Finish", "Id",
		"IsBudgeted", "IsGenericResource", "IsOverAllocated", "Modified", "Notes", "OvertimeCost", "OvertimeWork", "OvertimeWorkMilliseconds", "OvertimeWorkTimeSpan", "PeakWork",
		"PeakWorkMilliseconds", "PeakWorkTimeSpan", "PercentWorkComplete", "RegularWork", "RegularWorkMilliseconds", "RegularWorkTimeSpan", "RemainingCost", "RemainingOvertimeCost", "RemainingOvertimeWork", "RemainingOvertimeWorkMilliseconds",
		"RemainingOvertimeWorkTimeSpan", "RemainingWork", "RemainingWorkMilliseconds", "RemainingWorkTimeSpan", "ScheduleCostVariance", "Start", "Work", "WorkMilliseconds", "WorkTimeSpan", "WorkVariance",
		"WorkVarianceMilliseconds", "WorkVarianceTimeSpan"
	};

	private static string[] s_refProperties = new string[2] { "CustomFields", "EnterpriseResource" };

	private static Guid s_targetTypeId = new Guid("{2faf36df-9f78-4e6a-8438-d01689d9600d}");

	protected override Type TargetType => typeof(ProjectResource);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ProjectResource";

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
		if (!(target is ProjectResource projectResource))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualCost":
			CheckBlockedGetProperty("ActualCost", proxyContext);
			return projectResource.ActualCost;
		case "ActualCostWorkPerformed":
			CheckBlockedGetProperty("ActualCostWorkPerformed", proxyContext);
			return projectResource.ActualCostWorkPerformed;
		case "ActualCostWorkPerformedMilliseconds":
			CheckBlockedGetProperty("ActualCostWorkPerformedMilliseconds", proxyContext);
			return projectResource.ActualCostWorkPerformedMilliseconds;
		case "ActualCostWorkPerformedTimeSpan":
			CheckBlockedGetProperty("ActualCostWorkPerformedTimeSpan", proxyContext);
			return projectResource.ActualCostWorkPerformedTimeSpan;
		case "ActualOvertimeCost":
			CheckBlockedGetProperty("ActualOvertimeCost", proxyContext);
			return projectResource.ActualOvertimeCost;
		case "ActualOvertimeWork":
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			return projectResource.ActualOvertimeWork;
		case "ActualOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			return projectResource.ActualOvertimeWorkMilliseconds;
		case "ActualOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			return projectResource.ActualOvertimeWorkTimeSpan;
		case "ActualWork":
			CheckBlockedGetProperty("ActualWork", proxyContext);
			return projectResource.ActualWork;
		case "ActualWorkMilliseconds":
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			return projectResource.ActualWorkMilliseconds;
		case "ActualWorkTimeSpan":
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			return projectResource.ActualWorkTimeSpan;
		case "AvailableFrom":
			CheckBlockedGetProperty("AvailableFrom", proxyContext);
			return projectResource.AvailableFrom;
		case "AvailableTo":
			CheckBlockedGetProperty("AvailableTo", proxyContext);
			return projectResource.AvailableTo;
		case "BaselineCost":
			CheckBlockedGetProperty("BaselineCost", proxyContext);
			return projectResource.BaselineCost;
		case "BaselineWork":
			CheckBlockedGetProperty("BaselineWork", proxyContext);
			return projectResource.BaselineWork;
		case "BaselineWorkMilliseconds":
			CheckBlockedGetProperty("BaselineWorkMilliseconds", proxyContext);
			return projectResource.BaselineWorkMilliseconds;
		case "BaselineWorkTimeSpan":
			CheckBlockedGetProperty("BaselineWorkTimeSpan", proxyContext);
			return projectResource.BaselineWorkTimeSpan;
		case "BudetCostWorkPerformed":
			CheckBlockedGetProperty("BudetCostWorkPerformed", proxyContext);
			return projectResource.BudetCostWorkPerformed;
		case "BudgetedCost":
			CheckBlockedGetProperty("BudgetedCost", proxyContext);
			return projectResource.BudgetedCost;
		case "BudgetedCostWorkScheduled":
			CheckBlockedGetProperty("BudgetedCostWorkScheduled", proxyContext);
			return projectResource.BudgetedCostWorkScheduled;
		case "BudgetedWork":
			CheckBlockedGetProperty("BudgetedWork", proxyContext);
			return projectResource.BudgetedWork;
		case "BudgetedWorkMilliseconds":
			CheckBlockedGetProperty("BudgetedWorkMilliseconds", proxyContext);
			return projectResource.BudgetedWorkMilliseconds;
		case "BudgetedWorkTimeSpan":
			CheckBlockedGetProperty("BudgetedWorkTimeSpan", proxyContext);
			return projectResource.BudgetedWorkTimeSpan;
		case "Cost":
			CheckBlockedGetProperty("Cost", proxyContext);
			return projectResource.Cost;
		case "CostVariance":
			CheckBlockedGetProperty("CostVariance", proxyContext);
			return projectResource.CostVariance;
		case "CostVarianceAtCompletion":
			CheckBlockedGetProperty("CostVarianceAtCompletion", proxyContext);
			return projectResource.CostVarianceAtCompletion;
		case "Created":
			CheckBlockedGetProperty("Created", proxyContext);
			return projectResource.Created;
		case "CurrentCostVariance":
			CheckBlockedGetProperty("CurrentCostVariance", proxyContext);
			return projectResource.CurrentCostVariance;
		case "CustomFields":
			CheckBlockedGetProperty("CustomFields", proxyContext);
			return projectResource.CustomFields;
		case "EnterpriseResource":
			CheckBlockedGetProperty("EnterpriseResource", proxyContext);
			return projectResource.EnterpriseResource;
		case "Finish":
			CheckBlockedGetProperty("Finish", proxyContext);
			return projectResource.Finish;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return projectResource.Id;
		case "IsBudgeted":
			CheckBlockedGetProperty("IsBudgeted", proxyContext);
			return projectResource.IsBudgeted;
		case "IsGenericResource":
			CheckBlockedGetProperty("IsGenericResource", proxyContext);
			return projectResource.IsGenericResource;
		case "IsOverAllocated":
			CheckBlockedGetProperty("IsOverAllocated", proxyContext);
			return projectResource.IsOverAllocated;
		case "Modified":
			CheckBlockedGetProperty("Modified", proxyContext);
			return projectResource.Modified;
		case "Notes":
			CheckBlockedGetProperty("Notes", proxyContext);
			return projectResource.Notes;
		case "OvertimeCost":
			CheckBlockedGetProperty("OvertimeCost", proxyContext);
			return projectResource.OvertimeCost;
		case "OvertimeWork":
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			return projectResource.OvertimeWork;
		case "OvertimeWorkMilliseconds":
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			return projectResource.OvertimeWorkMilliseconds;
		case "OvertimeWorkTimeSpan":
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			return projectResource.OvertimeWorkTimeSpan;
		case "PeakWork":
			CheckBlockedGetProperty("PeakWork", proxyContext);
			return projectResource.PeakWork;
		case "PeakWorkMilliseconds":
			CheckBlockedGetProperty("PeakWorkMilliseconds", proxyContext);
			return projectResource.PeakWorkMilliseconds;
		case "PeakWorkTimeSpan":
			CheckBlockedGetProperty("PeakWorkTimeSpan", proxyContext);
			return projectResource.PeakWorkTimeSpan;
		case "PercentWorkComplete":
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			return projectResource.PercentWorkComplete;
		case "RegularWork":
			CheckBlockedGetProperty("RegularWork", proxyContext);
			return projectResource.RegularWork;
		case "RegularWorkMilliseconds":
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			return projectResource.RegularWorkMilliseconds;
		case "RegularWorkTimeSpan":
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			return projectResource.RegularWorkTimeSpan;
		case "RemainingCost":
			CheckBlockedGetProperty("RemainingCost", proxyContext);
			return projectResource.RemainingCost;
		case "RemainingOvertimeCost":
			CheckBlockedGetProperty("RemainingOvertimeCost", proxyContext);
			return projectResource.RemainingOvertimeCost;
		case "RemainingOvertimeWork":
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			return projectResource.RemainingOvertimeWork;
		case "RemainingOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			return projectResource.RemainingOvertimeWorkMilliseconds;
		case "RemainingOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			return projectResource.RemainingOvertimeWorkTimeSpan;
		case "RemainingWork":
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			return projectResource.RemainingWork;
		case "RemainingWorkMilliseconds":
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			return projectResource.RemainingWorkMilliseconds;
		case "RemainingWorkTimeSpan":
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			return projectResource.RemainingWorkTimeSpan;
		case "ScheduleCostVariance":
			CheckBlockedGetProperty("ScheduleCostVariance", proxyContext);
			return projectResource.ScheduleCostVariance;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return projectResource.Start;
		case "Work":
			CheckBlockedGetProperty("Work", proxyContext);
			return projectResource.Work;
		case "WorkMilliseconds":
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			return projectResource.WorkMilliseconds;
		case "WorkTimeSpan":
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			return projectResource.WorkTimeSpan;
		case "WorkVariance":
			CheckBlockedGetProperty("WorkVariance", proxyContext);
			return projectResource.WorkVariance;
		case "WorkVarianceMilliseconds":
			CheckBlockedGetProperty("WorkVarianceMilliseconds", proxyContext);
			return projectResource.WorkVarianceMilliseconds;
		case "WorkVarianceTimeSpan":
			CheckBlockedGetProperty("WorkVarianceTimeSpan", proxyContext);
			return projectResource.WorkVarianceTimeSpan;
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
		if (!(target is ProjectResource projectResource))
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
			DataConverter.WriteDouble(writer, projectResource.ActualCost, proxyContext);
			break;
		case "ActualCostWorkPerformed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualCostWorkPerformed", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.ActualCostWorkPerformed, proxyContext);
			break;
		case "ActualCostWorkPerformedMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualCostWorkPerformedMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.ActualCostWorkPerformedMilliseconds, proxyContext);
			break;
		case "ActualCostWorkPerformedTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualCostWorkPerformedTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.ActualCostWorkPerformedTimeSpan, proxyContext);
			break;
		case "ActualOvertimeCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.ActualOvertimeCost, proxyContext);
			break;
		case "ActualOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.ActualOvertimeWork, proxyContext);
			break;
		case "ActualOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.ActualOvertimeWorkMilliseconds, proxyContext);
			break;
		case "ActualOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.ActualOvertimeWorkTimeSpan, proxyContext);
			break;
		case "ActualWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.ActualWork, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.ActualWorkMilliseconds, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.ActualWorkTimeSpan, proxyContext);
			break;
		case "AvailableFrom":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AvailableFrom", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, projectResource.AvailableFrom, proxyContext);
			break;
		case "AvailableTo":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AvailableTo", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, projectResource.AvailableTo, proxyContext);
			break;
		case "BaselineCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.BaselineCost, proxyContext);
			break;
		case "BaselineWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.BaselineWork, proxyContext);
			break;
		case "BaselineWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.BaselineWorkMilliseconds, proxyContext);
			break;
		case "BaselineWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaselineWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.BaselineWorkTimeSpan, proxyContext);
			break;
		case "BudetCostWorkPerformed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudetCostWorkPerformed", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.BudetCostWorkPerformed, proxyContext);
			break;
		case "BudgetedCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.BudgetedCost, proxyContext);
			break;
		case "BudgetedCostWorkScheduled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedCostWorkScheduled", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.BudgetedCostWorkScheduled, proxyContext);
			break;
		case "BudgetedWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.BudgetedWork, proxyContext);
			break;
		case "BudgetedWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.BudgetedWorkMilliseconds, proxyContext);
			break;
		case "BudgetedWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.BudgetedWorkTimeSpan, proxyContext);
			break;
		case "Cost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Cost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.Cost, proxyContext);
			break;
		case "CostVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostVariance", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.CostVariance, proxyContext);
			break;
		case "CostVarianceAtCompletion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostVarianceAtCompletion", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.CostVarianceAtCompletion, proxyContext);
			break;
		case "Created":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Created", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, projectResource.Created, proxyContext);
			break;
		case "CurrentCostVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrentCostVariance", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.CurrentCostVariance, proxyContext);
			break;
		case "CustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, projectResource.CustomFields, field.ObjectQuery, proxyContext);
			break;
		case "EnterpriseResource":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnterpriseResource", proxyContext);
			flag = true;
			WriteQueryResult(writer, projectResource.EnterpriseResource, field.ObjectQuery, proxyContext);
			break;
		case "Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Finish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, projectResource.Finish, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, projectResource.Id, proxyContext);
			break;
		case "IsBudgeted":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsBudgeted", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, projectResource.IsBudgeted, proxyContext);
			break;
		case "IsGenericResource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsGenericResource", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, projectResource.IsGenericResource, proxyContext);
			break;
		case "IsOverAllocated":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsOverAllocated", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, projectResource.IsOverAllocated, proxyContext);
			break;
		case "Modified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Modified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, projectResource.Modified, proxyContext);
			break;
		case "Notes":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Notes", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.Notes, proxyContext);
			break;
		case "OvertimeCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.OvertimeCost, proxyContext);
			break;
		case "OvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.OvertimeWork, proxyContext);
			break;
		case "OvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.OvertimeWorkMilliseconds, proxyContext);
			break;
		case "OvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.OvertimeWorkTimeSpan, proxyContext);
			break;
		case "PeakWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PeakWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.PeakWork, proxyContext);
			break;
		case "PeakWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PeakWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.PeakWorkMilliseconds, proxyContext);
			break;
		case "PeakWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PeakWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.PeakWorkTimeSpan, proxyContext);
			break;
		case "PercentWorkComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.PercentWorkComplete, proxyContext);
			break;
		case "RegularWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.RegularWork, proxyContext);
			break;
		case "RegularWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.RegularWorkMilliseconds, proxyContext);
			break;
		case "RegularWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.RegularWorkTimeSpan, proxyContext);
			break;
		case "RemainingCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.RemainingCost, proxyContext);
			break;
		case "RemainingOvertimeCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.RemainingOvertimeCost, proxyContext);
			break;
		case "RemainingOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.RemainingOvertimeWork, proxyContext);
			break;
		case "RemainingOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.RemainingOvertimeWorkMilliseconds, proxyContext);
			break;
		case "RemainingOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.RemainingOvertimeWorkTimeSpan, proxyContext);
			break;
		case "RemainingWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.RemainingWork, proxyContext);
			break;
		case "RemainingWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.RemainingWorkMilliseconds, proxyContext);
			break;
		case "RemainingWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.RemainingWorkTimeSpan, proxyContext);
			break;
		case "ScheduleCostVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduleCostVariance", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectResource.ScheduleCostVariance, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, projectResource.Start, proxyContext);
			break;
		case "Work":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Work", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.Work, proxyContext);
			break;
		case "WorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.WorkMilliseconds, proxyContext);
			break;
		case "WorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.WorkTimeSpan, proxyContext);
			break;
		case "WorkVariance":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkVariance", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectResource.WorkVariance, proxyContext);
			break;
		case "WorkVarianceMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkVarianceMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectResource.WorkVarianceMilliseconds, proxyContext);
			break;
		case "WorkVarianceTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkVarianceTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectResource.WorkVarianceTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is ProjectResource projectResource)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualCost", proxyContext);
			writer.WriteName("ActualCost");
			proxyContext.BeginPerformanceMarker("ActualCost");
			DataConverter.WriteDouble(writer, projectResource.ActualCost, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCost");
			CheckBlockedGetProperty("ActualCostWorkPerformed", proxyContext);
			writer.WriteName("ActualCostWorkPerformed");
			proxyContext.BeginPerformanceMarker("ActualCostWorkPerformed");
			DataConverter.WriteString(writer, projectResource.ActualCostWorkPerformed, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCostWorkPerformed");
			CheckBlockedGetProperty("ActualCostWorkPerformedMilliseconds", proxyContext);
			writer.WriteName("ActualCostWorkPerformedMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualCostWorkPerformedMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.ActualCostWorkPerformedMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCostWorkPerformedMilliseconds");
			CheckBlockedGetProperty("ActualCostWorkPerformedTimeSpan", proxyContext);
			writer.WriteName("ActualCostWorkPerformedTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualCostWorkPerformedTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.ActualCostWorkPerformedTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCostWorkPerformedTimeSpan");
			CheckBlockedGetProperty("ActualOvertimeCost", proxyContext);
			writer.WriteName("ActualOvertimeCost");
			proxyContext.BeginPerformanceMarker("ActualOvertimeCost");
			DataConverter.WriteDouble(writer, projectResource.ActualOvertimeCost, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeCost");
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			writer.WriteName("ActualOvertimeWork");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWork");
			DataConverter.WriteString(writer, projectResource.ActualOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWork");
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("ActualOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.ActualOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("ActualOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.ActualOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("ActualWork", proxyContext);
			writer.WriteName("ActualWork");
			proxyContext.BeginPerformanceMarker("ActualWork");
			DataConverter.WriteString(writer, projectResource.ActualWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWork");
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			writer.WriteName("ActualWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.ActualWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkMilliseconds");
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			writer.WriteName("ActualWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.ActualWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkTimeSpan");
			CheckBlockedGetProperty("AvailableFrom", proxyContext);
			writer.WriteName("AvailableFrom");
			proxyContext.BeginPerformanceMarker("AvailableFrom");
			DataConverter.WriteDateTime(writer, projectResource.AvailableFrom, proxyContext);
			proxyContext.EndPerformanceMarker("AvailableFrom");
			CheckBlockedGetProperty("AvailableTo", proxyContext);
			writer.WriteName("AvailableTo");
			proxyContext.BeginPerformanceMarker("AvailableTo");
			DataConverter.WriteDateTime(writer, projectResource.AvailableTo, proxyContext);
			proxyContext.EndPerformanceMarker("AvailableTo");
			CheckBlockedGetProperty("BaselineCost", proxyContext);
			writer.WriteName("BaselineCost");
			proxyContext.BeginPerformanceMarker("BaselineCost");
			DataConverter.WriteDouble(writer, projectResource.BaselineCost, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineCost");
			CheckBlockedGetProperty("BaselineWork", proxyContext);
			writer.WriteName("BaselineWork");
			proxyContext.BeginPerformanceMarker("BaselineWork");
			DataConverter.WriteString(writer, projectResource.BaselineWork, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineWork");
			CheckBlockedGetProperty("BaselineWorkMilliseconds", proxyContext);
			writer.WriteName("BaselineWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("BaselineWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.BaselineWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineWorkMilliseconds");
			CheckBlockedGetProperty("BaselineWorkTimeSpan", proxyContext);
			writer.WriteName("BaselineWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("BaselineWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.BaselineWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("BaselineWorkTimeSpan");
			CheckBlockedGetProperty("BudetCostWorkPerformed", proxyContext);
			writer.WriteName("BudetCostWorkPerformed");
			proxyContext.BeginPerformanceMarker("BudetCostWorkPerformed");
			DataConverter.WriteDouble(writer, projectResource.BudetCostWorkPerformed, proxyContext);
			proxyContext.EndPerformanceMarker("BudetCostWorkPerformed");
			CheckBlockedGetProperty("BudgetedCost", proxyContext);
			writer.WriteName("BudgetedCost");
			proxyContext.BeginPerformanceMarker("BudgetedCost");
			DataConverter.WriteDouble(writer, projectResource.BudgetedCost, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedCost");
			CheckBlockedGetProperty("BudgetedCostWorkScheduled", proxyContext);
			writer.WriteName("BudgetedCostWorkScheduled");
			proxyContext.BeginPerformanceMarker("BudgetedCostWorkScheduled");
			DataConverter.WriteDouble(writer, projectResource.BudgetedCostWorkScheduled, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedCostWorkScheduled");
			CheckBlockedGetProperty("BudgetedWork", proxyContext);
			writer.WriteName("BudgetedWork");
			proxyContext.BeginPerformanceMarker("BudgetedWork");
			DataConverter.WriteString(writer, projectResource.BudgetedWork, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedWork");
			CheckBlockedGetProperty("BudgetedWorkMilliseconds", proxyContext);
			writer.WriteName("BudgetedWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("BudgetedWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.BudgetedWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedWorkMilliseconds");
			CheckBlockedGetProperty("BudgetedWorkTimeSpan", proxyContext);
			writer.WriteName("BudgetedWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("BudgetedWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.BudgetedWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedWorkTimeSpan");
			CheckBlockedGetProperty("Cost", proxyContext);
			writer.WriteName("Cost");
			proxyContext.BeginPerformanceMarker("Cost");
			DataConverter.WriteDouble(writer, projectResource.Cost, proxyContext);
			proxyContext.EndPerformanceMarker("Cost");
			CheckBlockedGetProperty("CostVariance", proxyContext);
			writer.WriteName("CostVariance");
			proxyContext.BeginPerformanceMarker("CostVariance");
			DataConverter.WriteDouble(writer, projectResource.CostVariance, proxyContext);
			proxyContext.EndPerformanceMarker("CostVariance");
			CheckBlockedGetProperty("CostVarianceAtCompletion", proxyContext);
			writer.WriteName("CostVarianceAtCompletion");
			proxyContext.BeginPerformanceMarker("CostVarianceAtCompletion");
			DataConverter.WriteDouble(writer, projectResource.CostVarianceAtCompletion, proxyContext);
			proxyContext.EndPerformanceMarker("CostVarianceAtCompletion");
			CheckBlockedGetProperty("Created", proxyContext);
			writer.WriteName("Created");
			proxyContext.BeginPerformanceMarker("Created");
			DataConverter.WriteDateTime(writer, projectResource.Created, proxyContext);
			proxyContext.EndPerformanceMarker("Created");
			CheckBlockedGetProperty("CurrentCostVariance", proxyContext);
			writer.WriteName("CurrentCostVariance");
			proxyContext.BeginPerformanceMarker("CurrentCostVariance");
			DataConverter.WriteDouble(writer, projectResource.CurrentCostVariance, proxyContext);
			proxyContext.EndPerformanceMarker("CurrentCostVariance");
			CheckBlockedGetProperty("Finish", proxyContext);
			writer.WriteName("Finish");
			proxyContext.BeginPerformanceMarker("Finish");
			DataConverter.WriteDateTime(writer, projectResource.Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Finish");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, projectResource.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsBudgeted", proxyContext);
			writer.WriteName("IsBudgeted");
			proxyContext.BeginPerformanceMarker("IsBudgeted");
			DataConverter.WriteBoolean(writer, projectResource.IsBudgeted, proxyContext);
			proxyContext.EndPerformanceMarker("IsBudgeted");
			CheckBlockedGetProperty("IsGenericResource", proxyContext);
			writer.WriteName("IsGenericResource");
			proxyContext.BeginPerformanceMarker("IsGenericResource");
			DataConverter.WriteBoolean(writer, projectResource.IsGenericResource, proxyContext);
			proxyContext.EndPerformanceMarker("IsGenericResource");
			CheckBlockedGetProperty("IsOverAllocated", proxyContext);
			writer.WriteName("IsOverAllocated");
			proxyContext.BeginPerformanceMarker("IsOverAllocated");
			DataConverter.WriteBoolean(writer, projectResource.IsOverAllocated, proxyContext);
			proxyContext.EndPerformanceMarker("IsOverAllocated");
			CheckBlockedGetProperty("Modified", proxyContext);
			writer.WriteName("Modified");
			proxyContext.BeginPerformanceMarker("Modified");
			DataConverter.WriteDateTime(writer, projectResource.Modified, proxyContext);
			proxyContext.EndPerformanceMarker("Modified");
			CheckBlockedGetProperty("Notes", proxyContext);
			writer.WriteName("Notes");
			proxyContext.BeginPerformanceMarker("Notes");
			DataConverter.WriteString(writer, projectResource.Notes, proxyContext);
			proxyContext.EndPerformanceMarker("Notes");
			CheckBlockedGetProperty("OvertimeCost", proxyContext);
			writer.WriteName("OvertimeCost");
			proxyContext.BeginPerformanceMarker("OvertimeCost");
			DataConverter.WriteDouble(writer, projectResource.OvertimeCost, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeCost");
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			writer.WriteName("OvertimeWork");
			proxyContext.BeginPerformanceMarker("OvertimeWork");
			DataConverter.WriteString(writer, projectResource.OvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWork");
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("OvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("OvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.OvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWorkMilliseconds");
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("OvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("OvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.OvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWorkTimeSpan");
			CheckBlockedGetProperty("PeakWork", proxyContext);
			writer.WriteName("PeakWork");
			proxyContext.BeginPerformanceMarker("PeakWork");
			DataConverter.WriteString(writer, projectResource.PeakWork, proxyContext);
			proxyContext.EndPerformanceMarker("PeakWork");
			CheckBlockedGetProperty("PeakWorkMilliseconds", proxyContext);
			writer.WriteName("PeakWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("PeakWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.PeakWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("PeakWorkMilliseconds");
			CheckBlockedGetProperty("PeakWorkTimeSpan", proxyContext);
			writer.WriteName("PeakWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("PeakWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.PeakWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("PeakWorkTimeSpan");
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			writer.WriteName("PercentWorkComplete");
			proxyContext.BeginPerformanceMarker("PercentWorkComplete");
			DataConverter.WriteInt32(writer, projectResource.PercentWorkComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentWorkComplete");
			CheckBlockedGetProperty("RegularWork", proxyContext);
			writer.WriteName("RegularWork");
			proxyContext.BeginPerformanceMarker("RegularWork");
			DataConverter.WriteString(writer, projectResource.RegularWork, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWork");
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			writer.WriteName("RegularWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RegularWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.RegularWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkMilliseconds");
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			writer.WriteName("RegularWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RegularWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.RegularWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkTimeSpan");
			CheckBlockedGetProperty("RemainingCost", proxyContext);
			writer.WriteName("RemainingCost");
			proxyContext.BeginPerformanceMarker("RemainingCost");
			DataConverter.WriteDouble(writer, projectResource.RemainingCost, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingCost");
			CheckBlockedGetProperty("RemainingOvertimeCost", proxyContext);
			writer.WriteName("RemainingOvertimeCost");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeCost");
			DataConverter.WriteDouble(writer, projectResource.RemainingOvertimeCost, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeCost");
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			writer.WriteName("RemainingOvertimeWork");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWork");
			DataConverter.WriteString(writer, projectResource.RemainingOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWork");
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("RemainingOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.RemainingOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("RemainingOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.RemainingOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			writer.WriteName("RemainingWork");
			proxyContext.BeginPerformanceMarker("RemainingWork");
			DataConverter.WriteString(writer, projectResource.RemainingWork, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWork");
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			writer.WriteName("RemainingWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.RemainingWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkMilliseconds");
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			writer.WriteName("RemainingWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.RemainingWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkTimeSpan");
			CheckBlockedGetProperty("ScheduleCostVariance", proxyContext);
			writer.WriteName("ScheduleCostVariance");
			proxyContext.BeginPerformanceMarker("ScheduleCostVariance");
			DataConverter.WriteDouble(writer, projectResource.ScheduleCostVariance, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduleCostVariance");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, projectResource.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
			CheckBlockedGetProperty("Work", proxyContext);
			writer.WriteName("Work");
			proxyContext.BeginPerformanceMarker("Work");
			DataConverter.WriteString(writer, projectResource.Work, proxyContext);
			proxyContext.EndPerformanceMarker("Work");
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			writer.WriteName("WorkMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.WorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkMilliseconds");
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			writer.WriteName("WorkTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.WorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("WorkTimeSpan");
			CheckBlockedGetProperty("WorkVariance", proxyContext);
			writer.WriteName("WorkVariance");
			proxyContext.BeginPerformanceMarker("WorkVariance");
			DataConverter.WriteString(writer, projectResource.WorkVariance, proxyContext);
			proxyContext.EndPerformanceMarker("WorkVariance");
			CheckBlockedGetProperty("WorkVarianceMilliseconds", proxyContext);
			writer.WriteName("WorkVarianceMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkVarianceMilliseconds");
			DataConverter.WriteInt32(writer, projectResource.WorkVarianceMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkVarianceMilliseconds");
			CheckBlockedGetProperty("WorkVarianceTimeSpan", proxyContext);
			writer.WriteName("WorkVarianceTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkVarianceTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectResource.WorkVarianceTimeSpan, proxyContext);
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
			Name = "ActualCostWorkPerformed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActualCostWorkPerformed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualCostWorkPerformedMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ActualCostWorkPerformedMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualCostWorkPerformedTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "ActualCostWorkPerformedTimeSpan",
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
			Name = "AvailableFrom",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "AvailableFrom",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AvailableTo",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "AvailableTo",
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
			Name = "BudetCostWorkPerformed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "BudetCostWorkPerformed",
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
			Name = "EnterpriseResource",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseResource),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EnterpriseResource",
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
			Name = "IsBudgeted",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsBudgeted",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsGenericResource",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsGenericResource",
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
			Name = "PeakWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PeakWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PeakWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "PeakWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PeakWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "PeakWorkTimeSpan",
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
