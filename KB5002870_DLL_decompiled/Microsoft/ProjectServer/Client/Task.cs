using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.Task", ServerTypeId = "{007c628f-e1dd-4787-8bcd-7831952571f2}")]
public class Task : ClientObject
{
	[Remote]
	public double ActualCostWorkPerformed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualCostWorkPerformed");
			return (double)((ClientObject)this).ObjectData.Properties["ActualCostWorkPerformed"];
		}
	}

	[Remote]
	public string ActualDuration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualDuration");
			return (string)((ClientObject)this).ObjectData.Properties["ActualDuration"];
		}
	}

	[Remote]
	public TimeSpan ActualDurationTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualDurationTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ActualDurationTimeSpan"];
		}
	}

	[Remote]
	public double ActualOvertimeCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualOvertimeCost");
			return (double)((ClientObject)this).ObjectData.Properties["ActualOvertimeCost"];
		}
	}

	[Remote]
	public string ActualOvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualOvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["ActualOvertimeWork"];
		}
	}

	[Remote]
	public TimeSpan ActualOvertimeWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualOvertimeWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ActualOvertimeWorkTimeSpan"];
		}
	}

	[Remote]
	public double BaselineCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineCost");
			return (double)((ClientObject)this).ObjectData.Properties["BaselineCost"];
		}
	}

	[Remote]
	public string BaselineDuration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineDuration");
			return (string)((ClientObject)this).ObjectData.Properties["BaselineDuration"];
		}
	}

	[Remote]
	public TimeSpan BaselineDurationTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineDurationTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["BaselineDurationTimeSpan"];
		}
	}

	[Remote]
	public DateTime BaselineFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineFinish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["BaselineFinish"];
		}
	}

	[Remote]
	public DateTime BaselineStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["BaselineStart"];
		}
	}

	[Remote]
	public string BaselineWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineWork");
			return (string)((ClientObject)this).ObjectData.Properties["BaselineWork"];
		}
	}

	[Remote]
	public TimeSpan BaselineWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["BaselineWorkTimeSpan"];
		}
	}

	[Remote]
	public double BudgetCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetCost");
			return (double)((ClientObject)this).ObjectData.Properties["BudgetCost"];
		}
	}

	[Remote]
	public double BudgetedCostWorkPerformed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedCostWorkPerformed");
			return (double)((ClientObject)this).ObjectData.Properties["BudgetedCostWorkPerformed"];
		}
	}

	[Remote]
	public double BudgetedCostWorkScheduled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedCostWorkScheduled");
			return (double)((ClientObject)this).ObjectData.Properties["BudgetedCostWorkScheduled"];
		}
	}

	[Remote]
	public string Contact
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Contact");
			return (string)((ClientObject)this).ObjectData.Properties["Contact"];
		}
	}

	[Remote]
	public double CostPerformanceIndex
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostPerformanceIndex");
			return (double)((ClientObject)this).ObjectData.Properties["CostPerformanceIndex"];
		}
	}

	[Remote]
	public double CostVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostVariance");
			return (double)((ClientObject)this).ObjectData.Properties["CostVariance"];
		}
	}

	[Remote]
	public double CostVarianceAtCompletion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostVarianceAtCompletion");
			return (double)((ClientObject)this).ObjectData.Properties["CostVarianceAtCompletion"];
		}
	}

	[Remote]
	public int CostVariancePercentage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostVariancePercentage");
			return (int)((ClientObject)this).ObjectData.Properties["CostVariancePercentage"];
		}
	}

	[Remote]
	public DateTime Created
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Created");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Created"];
		}
	}

	[Remote]
	public double CurrentCostVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrentCostVariance");
			return (double)((ClientObject)this).ObjectData.Properties["CurrentCostVariance"];
		}
	}

	[Remote]
	public CustomFieldCollection CustomFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			CustomFieldCollection customFieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CustomFields", out var value))
			{
				customFieldCollection = (CustomFieldCollection)value;
			}
			else
			{
				customFieldCollection = new CustomFieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CustomFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CustomFields"] = customFieldCollection;
			}
			return customFieldCollection;
		}
	}

	[Remote]
	public string DurationVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DurationVariance");
			return (string)((ClientObject)this).ObjectData.Properties["DurationVariance"];
		}
	}

	[Remote]
	public TimeSpan DurationVarianceTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DurationVarianceTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["DurationVarianceTimeSpan"];
		}
	}

	[Remote]
	public DateTime EarliestFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EarliestFinish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["EarliestFinish"];
		}
	}

	[Remote]
	public DateTime EarliestStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EarliestStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["EarliestStart"];
		}
	}

	[Remote]
	public double EstimateAtCompletion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EstimateAtCompletion");
			return (double)((ClientObject)this).ObjectData.Properties["EstimateAtCompletion"];
		}
	}

	[Remote]
	public Guid ExternalProjectUid
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExternalProjectUid");
			return (Guid)((ClientObject)this).ObjectData.Properties["ExternalProjectUid"];
		}
	}

	[Remote]
	public Guid ExternalTaskUid
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExternalTaskUid");
			return (Guid)((ClientObject)this).ObjectData.Properties["ExternalTaskUid"];
		}
	}

	[Remote]
	public string FinishSlack
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FinishSlack");
			return (string)((ClientObject)this).ObjectData.Properties["FinishSlack"];
		}
	}

	[Remote]
	public TimeSpan FinishSlackTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FinishSlackTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["FinishSlackTimeSpan"];
		}
	}

	[Remote]
	public string FinishVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FinishVariance");
			return (string)((ClientObject)this).ObjectData.Properties["FinishVariance"];
		}
	}

	[Remote]
	public TimeSpan FinishVarianceTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FinishVarianceTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["FinishVarianceTimeSpan"];
		}
	}

	[Remote]
	public FixedCostAccrual FixedCostAccrual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FixedCostAccrual");
			return (FixedCostAccrual)((ClientObject)this).ObjectData.Properties["FixedCostAccrual"];
		}
	}

	[Remote]
	public string FreeSlack
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FreeSlack");
			return (string)((ClientObject)this).ObjectData.Properties["FreeSlack"];
		}
	}

	[Remote]
	public TimeSpan FreeSlackTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FreeSlackTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["FreeSlackTimeSpan"];
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public bool IgnoreResourceCalendar
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IgnoreResourceCalendar");
			return (bool)((ClientObject)this).ObjectData.Properties["IgnoreResourceCalendar"];
		}
	}

	[Remote]
	public bool IsCritical
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsCritical");
			return (bool)((ClientObject)this).ObjectData.Properties["IsCritical"];
		}
	}

	[Remote]
	public bool IsDurationEstimate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsDurationEstimate");
			return (bool)((ClientObject)this).ObjectData.Properties["IsDurationEstimate"];
		}
	}

	[Remote]
	public bool IsExternalTask
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsExternalTask");
			return (bool)((ClientObject)this).ObjectData.Properties["IsExternalTask"];
		}
	}

	[Remote]
	public bool IsOverAllocated
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsOverAllocated");
			return (bool)((ClientObject)this).ObjectData.Properties["IsOverAllocated"];
		}
	}

	[Remote]
	public bool IsRecurring
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsRecurring");
			return (bool)((ClientObject)this).ObjectData.Properties["IsRecurring"];
		}
	}

	[Remote]
	public bool IsRecurringSummary
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsRecurringSummary");
			return (bool)((ClientObject)this).ObjectData.Properties["IsRecurringSummary"];
		}
	}

	[Remote]
	public bool IsRolledUp
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsRolledUp");
			return (bool)((ClientObject)this).ObjectData.Properties["IsRolledUp"];
		}
	}

	[Remote]
	public bool IsSubProject
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSubProject");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSubProject"];
		}
	}

	[Remote]
	public bool IsSubProjectReadOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSubProjectReadOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSubProjectReadOnly"];
		}
	}

	[Remote]
	public bool IsSubProjectScheduledFromFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSubProjectScheduledFromFinish");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSubProjectScheduledFromFinish"];
		}
	}

	[Remote]
	public bool IsSummary
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSummary");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSummary"];
		}
	}

	[Remote]
	public DateTime LatestFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LatestFinish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LatestFinish"];
		}
	}

	[Remote]
	public DateTime LatestStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LatestStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LatestStart"];
		}
	}

	[Remote]
	public string LevelingDelay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LevelingDelay");
			return (string)((ClientObject)this).ObjectData.Properties["LevelingDelay"];
		}
	}

	[Remote]
	public TimeSpan LevelingDelayTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LevelingDelayTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["LevelingDelayTimeSpan"];
		}
	}

	[Remote]
	public DateTime Modified
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Modified");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Modified"];
		}
	}

	[Remote]
	public string Notes
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Notes");
			return (string)((ClientObject)this).ObjectData.Properties["Notes"];
		}
	}

	[Remote]
	public string OutlinePosition
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OutlinePosition");
			return (string)((ClientObject)this).ObjectData.Properties["OutlinePosition"];
		}
	}

	[Remote]
	public double OvertimeCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeCost");
			return (double)((ClientObject)this).ObjectData.Properties["OvertimeCost"];
		}
	}

	[Remote]
	public string OvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["OvertimeWork"];
		}
	}

	[Remote]
	public TimeSpan OvertimeWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["OvertimeWorkTimeSpan"];
		}
	}

	[Remote]
	public int PercentWorkComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PercentWorkComplete");
			return (int)((ClientObject)this).ObjectData.Properties["PercentWorkComplete"];
		}
	}

	[Remote]
	public DateTime PreLevelingFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PreLevelingFinish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["PreLevelingFinish"];
		}
	}

	[Remote]
	public DateTime PreLevelingStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PreLevelingStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["PreLevelingStart"];
		}
	}

	[Remote]
	public string RegularWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RegularWork");
			return (string)((ClientObject)this).ObjectData.Properties["RegularWork"];
		}
	}

	[Remote]
	public TimeSpan RegularWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RegularWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RegularWorkTimeSpan"];
		}
	}

	[Remote]
	public double RemainingCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingCost");
			return (double)((ClientObject)this).ObjectData.Properties["RemainingCost"];
		}
	}

	[Remote]
	public double RemainingOvertimeCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingOvertimeCost");
			return (double)((ClientObject)this).ObjectData.Properties["RemainingOvertimeCost"];
		}
	}

	[Remote]
	public string RemainingOvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingOvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["RemainingOvertimeWork"];
		}
	}

	[Remote]
	public TimeSpan RemainingOvertimeWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingOvertimeWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RemainingOvertimeWorkTimeSpan"];
		}
	}

	[Remote]
	public string RemainingWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingWork");
			return (string)((ClientObject)this).ObjectData.Properties["RemainingWork"];
		}
	}

	[Remote]
	public TimeSpan RemainingWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RemainingWorkTimeSpan"];
		}
	}

	[Remote]
	public DateTime Resume
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Resume");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Resume"];
		}
	}

	[Remote]
	public double ScheduleCostVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScheduleCostVariance");
			return (double)((ClientObject)this).ObjectData.Properties["ScheduleCostVariance"];
		}
	}

	[Remote]
	public string ScheduledDuration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScheduledDuration");
			return (string)((ClientObject)this).ObjectData.Properties["ScheduledDuration"];
		}
	}

	[Remote]
	public TimeSpan ScheduledDurationTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScheduledDurationTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ScheduledDurationTimeSpan"];
		}
	}

	[Remote]
	public DateTime ScheduledFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScheduledFinish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ScheduledFinish"];
		}
	}

	[Remote]
	public DateTime ScheduledStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScheduledStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ScheduledStart"];
		}
	}

	[Remote]
	public double SchedulePerformanceIndex
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SchedulePerformanceIndex");
			return (double)((ClientObject)this).ObjectData.Properties["SchedulePerformanceIndex"];
		}
	}

	[Remote]
	public int ScheduleVariancePercentage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScheduleVariancePercentage");
			return (int)((ClientObject)this).ObjectData.Properties["ScheduleVariancePercentage"];
		}
	}

	[Remote]
	public string StartSlack
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StartSlack");
			return (string)((ClientObject)this).ObjectData.Properties["StartSlack"];
		}
	}

	[Remote]
	public TimeSpan StartSlackTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StartSlackTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["StartSlackTimeSpan"];
		}
	}

	[Remote]
	public string StartVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StartVariance");
			return (string)((ClientObject)this).ObjectData.Properties["StartVariance"];
		}
	}

	[Remote]
	public TimeSpan StartVarianceTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StartVarianceTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["StartVarianceTimeSpan"];
		}
	}

	[Remote]
	public DateTime Stop
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Stop");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Stop"];
		}
	}

	[Remote]
	public PublishedProject SubProject
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedProject publishedProject;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SubProject", out var value))
			{
				publishedProject = (PublishedProject)value;
			}
			else
			{
				publishedProject = new PublishedProject(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SubProject"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SubProject"] = publishedProject;
			}
			return publishedProject;
		}
	}

	[Remote]
	public double ToCompletePerformanceIndex
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ToCompletePerformanceIndex");
			return (double)((ClientObject)this).ObjectData.Properties["ToCompletePerformanceIndex"];
		}
	}

	[Remote]
	public string TotalSlack
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalSlack");
			return (string)((ClientObject)this).ObjectData.Properties["TotalSlack"];
		}
	}

	[Remote]
	public TimeSpan TotalSlackTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalSlackTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["TotalSlackTimeSpan"];
		}
	}

	[Remote]
	public string WorkBreakdownStructure
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkBreakdownStructure");
			return (string)((ClientObject)this).ObjectData.Properties["WorkBreakdownStructure"];
		}
	}

	[Remote]
	public string WorkVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkVariance");
			return (string)((ClientObject)this).ObjectData.Properties["WorkVariance"];
		}
	}

	[Remote]
	public TimeSpan WorkVarianceTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkVarianceTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["WorkVarianceTimeSpan"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Task(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "ActualCostWorkPerformed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualCostWorkPerformed"] = reader.ReadDouble();
			break;
		case "ActualDuration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualDuration"] = reader.ReadString();
			break;
		case "ActualDurationTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualDurationTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "ActualOvertimeCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualOvertimeCost"] = reader.ReadDouble();
			break;
		case "ActualOvertimeWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualOvertimeWork"] = reader.ReadString();
			break;
		case "ActualOvertimeWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualOvertimeWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "BaselineCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineCost"] = reader.ReadDouble();
			break;
		case "BaselineDuration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineDuration"] = reader.ReadString();
			break;
		case "BaselineDurationTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineDurationTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "BaselineFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineFinish"] = reader.ReadDateTime();
			break;
		case "BaselineStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineStart"] = reader.ReadDateTime();
			break;
		case "BaselineWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineWork"] = reader.ReadString();
			break;
		case "BaselineWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "BudgetCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetCost"] = reader.ReadDouble();
			break;
		case "BudgetedCostWorkPerformed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedCostWorkPerformed"] = reader.ReadDouble();
			break;
		case "BudgetedCostWorkScheduled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedCostWorkScheduled"] = reader.ReadDouble();
			break;
		case "Contact":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Contact"] = reader.ReadString();
			break;
		case "CostPerformanceIndex":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostPerformanceIndex"] = reader.ReadDouble();
			break;
		case "CostVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostVariance"] = reader.ReadDouble();
			break;
		case "CostVarianceAtCompletion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostVarianceAtCompletion"] = reader.ReadDouble();
			break;
		case "CostVariancePercentage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostVariancePercentage"] = reader.ReadInt32();
			break;
		case "Created":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Created"] = reader.ReadDateTime();
			break;
		case "CurrentCostVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrentCostVariance"] = reader.ReadDouble();
			break;
		case "CustomFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CustomFields", (object)CustomFields, reader);
			((ClientObject)CustomFields).FromJson(reader);
			break;
		case "DurationVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DurationVariance"] = reader.ReadString();
			break;
		case "DurationVarianceTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DurationVarianceTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "EarliestFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EarliestFinish"] = reader.ReadDateTime();
			break;
		case "EarliestStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EarliestStart"] = reader.ReadDateTime();
			break;
		case "EstimateAtCompletion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EstimateAtCompletion"] = reader.ReadDouble();
			break;
		case "ExternalProjectUid":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExternalProjectUid"] = reader.ReadGuid();
			break;
		case "ExternalTaskUid":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExternalTaskUid"] = reader.ReadGuid();
			break;
		case "FinishSlack":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FinishSlack"] = reader.ReadString();
			break;
		case "FinishSlackTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FinishSlackTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "FinishVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FinishVariance"] = reader.ReadString();
			break;
		case "FinishVarianceTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FinishVarianceTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "FixedCostAccrual":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FixedCostAccrual"] = reader.ReadEnum<FixedCostAccrual>();
			break;
		case "FreeSlack":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FreeSlack"] = reader.ReadString();
			break;
		case "FreeSlackTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FreeSlackTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "IgnoreResourceCalendar":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IgnoreResourceCalendar"] = reader.ReadBoolean();
			break;
		case "IsCritical":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsCritical"] = reader.ReadBoolean();
			break;
		case "IsDurationEstimate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsDurationEstimate"] = reader.ReadBoolean();
			break;
		case "IsExternalTask":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsExternalTask"] = reader.ReadBoolean();
			break;
		case "IsOverAllocated":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsOverAllocated"] = reader.ReadBoolean();
			break;
		case "IsRecurring":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsRecurring"] = reader.ReadBoolean();
			break;
		case "IsRecurringSummary":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsRecurringSummary"] = reader.ReadBoolean();
			break;
		case "IsRolledUp":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsRolledUp"] = reader.ReadBoolean();
			break;
		case "IsSubProject":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSubProject"] = reader.ReadBoolean();
			break;
		case "IsSubProjectReadOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSubProjectReadOnly"] = reader.ReadBoolean();
			break;
		case "IsSubProjectScheduledFromFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSubProjectScheduledFromFinish"] = reader.ReadBoolean();
			break;
		case "IsSummary":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSummary"] = reader.ReadBoolean();
			break;
		case "LatestFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LatestFinish"] = reader.ReadDateTime();
			break;
		case "LatestStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LatestStart"] = reader.ReadDateTime();
			break;
		case "LevelingDelay":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LevelingDelay"] = reader.ReadString();
			break;
		case "LevelingDelayTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LevelingDelayTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Modified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Modified"] = reader.ReadDateTime();
			break;
		case "Notes":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Notes"] = reader.ReadString();
			break;
		case "OutlinePosition":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OutlinePosition"] = reader.ReadString();
			break;
		case "OvertimeCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeCost"] = reader.ReadDouble();
			break;
		case "OvertimeWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeWork"] = reader.ReadString();
			break;
		case "OvertimeWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "PercentWorkComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PercentWorkComplete"] = reader.ReadInt32();
			break;
		case "PreLevelingFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PreLevelingFinish"] = reader.ReadDateTime();
			break;
		case "PreLevelingStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PreLevelingStart"] = reader.ReadDateTime();
			break;
		case "RegularWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RegularWork"] = reader.ReadString();
			break;
		case "RegularWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RegularWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "RemainingCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingCost"] = reader.ReadDouble();
			break;
		case "RemainingOvertimeCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeCost"] = reader.ReadDouble();
			break;
		case "RemainingOvertimeWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeWork"] = reader.ReadString();
			break;
		case "RemainingOvertimeWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "RemainingWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingWork"] = reader.ReadString();
			break;
		case "RemainingWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Resume":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Resume"] = reader.ReadDateTime();
			break;
		case "ScheduleCostVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ScheduleCostVariance"] = reader.ReadDouble();
			break;
		case "ScheduledDuration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ScheduledDuration"] = reader.ReadString();
			break;
		case "ScheduledDurationTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ScheduledDurationTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "ScheduledFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ScheduledFinish"] = reader.ReadDateTime();
			break;
		case "ScheduledStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ScheduledStart"] = reader.ReadDateTime();
			break;
		case "SchedulePerformanceIndex":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SchedulePerformanceIndex"] = reader.ReadDouble();
			break;
		case "ScheduleVariancePercentage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ScheduleVariancePercentage"] = reader.ReadInt32();
			break;
		case "StartSlack":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StartSlack"] = reader.ReadString();
			break;
		case "StartSlackTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StartSlackTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "StartVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StartVariance"] = reader.ReadString();
			break;
		case "StartVarianceTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StartVarianceTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Stop":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Stop"] = reader.ReadDateTime();
			break;
		case "SubProject":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SubProject", (object)SubProject, reader);
			((ClientObject)SubProject).FromJson(reader);
			break;
		case "ToCompletePerformanceIndex":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ToCompletePerformanceIndex"] = reader.ReadDouble();
			break;
		case "TotalSlack":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalSlack"] = reader.ReadString();
			break;
		case "TotalSlackTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalSlackTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "WorkBreakdownStructure":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkBreakdownStructure"] = reader.ReadString();
			break;
		case "WorkVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkVariance"] = reader.ReadString();
			break;
		case "WorkVarianceTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkVarianceTimeSpan"] = reader.ReadTimeSpan();
			break;
		}
		return flag;
	}
}
