using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.DraftTask", ServerTypeId = "{e2abe8fc-b8d6-4149-85a8-acb96ef6174b}")]
public class DraftTask : Task
{
	public Dictionary<string, object> FieldValues
	{
		get
		{
			Dictionary<string, object> dictionary = null;
			object value = null;
			if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("$m_dict", out value))
			{
				dictionary = value as Dictionary<string, object>;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
				((ClientObject)this).ObjectData.MethodReturnObjects["$m_dict"] = dictionary;
			}
			return dictionary;
		}
	}

	public object this[string fieldName]
	{
		[PseudoRemote(Name = "GetFieldValue")]
		get
		{
			return GetFieldValue(fieldName);
		}
		[Remote(Name = "SetCustomFieldValue")]
		set
		{
			SetCustomFieldValue(fieldName, value);
		}
	}

	[Remote]
	public double ActualCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualCost");
			return (double)((ClientObject)this).ObjectData.Properties["ActualCost"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualCost"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualCost", (object)value));
			}
		}
	}

	[Remote]
	public DateTime ActualFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualFinish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ActualFinish"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualFinish"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualFinish", (object)value));
			}
		}
	}

	[Remote]
	public DateTime ActualStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ActualStart"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualStart"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualStart", (object)value));
			}
		}
	}

	[Remote]
	public string ActualWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualWork");
			return (string)((ClientObject)this).ObjectData.Properties["ActualWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan ActualWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ActualWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public DraftAssignmentCollection Assignments
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftAssignmentCollection draftAssignmentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Assignments", out var value))
			{
				draftAssignmentCollection = (DraftAssignmentCollection)value;
			}
			else
			{
				draftAssignmentCollection = new DraftAssignmentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Assignments"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Assignments"] = draftAssignmentCollection;
			}
			return draftAssignmentCollection;
		}
	}

	[Remote]
	public string BudgetWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetWork");
			return (string)((ClientObject)this).ObjectData.Properties["BudgetWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["BudgetWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "BudgetWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan BudgetWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["BudgetWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["BudgetWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "BudgetWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public Calendar Calendar
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Calendar calendar;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Calendar", out var value))
			{
				calendar = (Calendar)value;
			}
			else
			{
				calendar = new Calendar(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Calendar"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Calendar"] = calendar;
			}
			return calendar;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["Calendar"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Calendar", (object)value));
			}
		}
	}

	[Remote]
	public DateTime Completion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Completion");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Completion"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Completion"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Completion", (object)value));
			}
		}
	}

	[Remote]
	public DateTime ConstraintStartEnd
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ConstraintStartEnd");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ConstraintStartEnd"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ConstraintStartEnd"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ConstraintStartEnd", (object)value));
			}
		}
	}

	[Remote]
	public ConstraintType ConstraintType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ConstraintType");
			return (ConstraintType)((ClientObject)this).ObjectData.Properties["ConstraintType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ConstraintType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ConstraintType", (object)value));
			}
		}
	}

	[Remote]
	public double Cost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Cost");
			return (double)((ClientObject)this).ObjectData.Properties["Cost"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Cost"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Cost", (object)value));
			}
		}
	}

	[Remote]
	public DateTime Deadline
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Deadline");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Deadline"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Deadline"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Deadline", (object)value));
			}
		}
	}

	[Remote]
	public string Duration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Duration");
			return (string)((ClientObject)this).ObjectData.Properties["Duration"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Duration"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Duration", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan DurationTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DurationTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["DurationTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DurationTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DurationTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public DateTime Finish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Finish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Finish"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Finish"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Finish", (object)value));
			}
		}
	}

	[Remote]
	public string FinishText
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FinishText");
			return (string)((ClientObject)this).ObjectData.Properties["FinishText"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["FinishText"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "FinishText", (object)value));
			}
		}
	}

	[Remote]
	public double FixedCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FixedCost");
			return (double)((ClientObject)this).ObjectData.Properties["FixedCost"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["FixedCost"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "FixedCost", (object)value));
			}
		}
	}

	[Remote]
	public bool IsActive
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsActive");
			return (bool)((ClientObject)this).ObjectData.Properties["IsActive"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsActive"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsActive", (object)value));
			}
		}
	}

	[Remote]
	public bool IsEffortDriven
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsEffortDriven");
			return (bool)((ClientObject)this).ObjectData.Properties["IsEffortDriven"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsEffortDriven"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsEffortDriven", (object)value));
			}
		}
	}

	[Remote]
	public bool IsLockedByManager
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsLockedByManager");
			return (bool)((ClientObject)this).ObjectData.Properties["IsLockedByManager"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsLockedByManager"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsLockedByManager", (object)value));
			}
		}
	}

	[Remote]
	public bool IsManual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsManual");
			return (bool)((ClientObject)this).ObjectData.Properties["IsManual"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsManual"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsManual", (object)value));
			}
		}
	}

	[Remote]
	public bool IsMarked
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsMarked");
			return (bool)((ClientObject)this).ObjectData.Properties["IsMarked"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsMarked"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsMarked", (object)value));
			}
		}
	}

	[Remote]
	public bool IsMilestone
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsMilestone");
			return (bool)((ClientObject)this).ObjectData.Properties["IsMilestone"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsMilestone"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsMilestone", (object)value));
			}
		}
	}

	[Remote]
	public bool LevelingAdjustsAssignments
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LevelingAdjustsAssignments");
			return (bool)((ClientObject)this).ObjectData.Properties["LevelingAdjustsAssignments"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LevelingAdjustsAssignments"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LevelingAdjustsAssignments", (object)value));
			}
		}
	}

	[Remote]
	public bool LevelingCanSplit
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LevelingCanSplit");
			return (bool)((ClientObject)this).ObjectData.Properties["LevelingCanSplit"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LevelingCanSplit"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LevelingCanSplit", (object)value));
			}
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Name"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Name", (object)value));
			}
		}
	}

	[Remote]
	public int OutlineLevel
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OutlineLevel");
			return (int)((ClientObject)this).ObjectData.Properties["OutlineLevel"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OutlineLevel"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OutlineLevel", (object)value));
			}
		}
	}

	[Remote]
	public DraftTask Parent
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftTask draftTask;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Parent", out var value))
			{
				draftTask = (DraftTask)value;
			}
			else
			{
				draftTask = new DraftTask(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Parent"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Parent"] = draftTask;
			}
			return draftTask;
		}
	}

	[Remote]
	public int PercentComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PercentComplete");
			return (int)((ClientObject)this).ObjectData.Properties["PercentComplete"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PercentComplete"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PercentComplete", (object)value));
			}
		}
	}

	[Remote]
	public int PercentPhysicalWorkComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PercentPhysicalWorkComplete");
			return (int)((ClientObject)this).ObjectData.Properties["PercentPhysicalWorkComplete"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PercentPhysicalWorkComplete"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PercentPhysicalWorkComplete", (object)value));
			}
		}
	}

	[Remote]
	public DraftTaskLinkCollection Predecessors
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftTaskLinkCollection draftTaskLinkCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Predecessors", out var value))
			{
				draftTaskLinkCollection = (DraftTaskLinkCollection)value;
			}
			else
			{
				draftTaskLinkCollection = new DraftTaskLinkCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Predecessors"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Predecessors"] = draftTaskLinkCollection;
			}
			return draftTaskLinkCollection;
		}
	}

	[Remote]
	public int Priority
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Priority");
			return (int)((ClientObject)this).ObjectData.Properties["Priority"];
		}
		set
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value < 0)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
				if (value > 1000)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["Priority"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Priority", (object)value));
			}
		}
	}

	[Remote]
	public string RemainingDuration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingDuration");
			return (string)((ClientObject)this).ObjectData.Properties["RemainingDuration"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingDuration"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingDuration", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan RemainingDurationTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingDurationTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RemainingDurationTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingDurationTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingDurationTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public DateTime Start
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Start");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Start"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Start"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Start", (object)value));
			}
		}
	}

	[Remote]
	public string StartText
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StartText");
			return (string)((ClientObject)this).ObjectData.Properties["StartText"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["StartText"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "StartText", (object)value));
			}
		}
	}

	[Remote]
	public User StatusManager
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			User val;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("StatusManager", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "StatusManager"));
				((ClientObject)this).ObjectData.ClientObjectProperties["StatusManager"] = val;
			}
			return val;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["StatusManager"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "StatusManager", (object)value));
			}
		}
	}

	[Remote]
	public DraftTaskLinkCollection Successors
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftTaskLinkCollection draftTaskLinkCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Successors", out var value))
			{
				draftTaskLinkCollection = (DraftTaskLinkCollection)value;
			}
			else
			{
				draftTaskLinkCollection = new DraftTaskLinkCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Successors"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Successors"] = draftTaskLinkCollection;
			}
			return draftTaskLinkCollection;
		}
	}

	[Remote]
	public TaskType TaskType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TaskType");
			return (TaskType)((ClientObject)this).ObjectData.Properties["TaskType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TaskType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TaskType", (object)value));
			}
		}
	}

	[Remote]
	public bool UsePercentPhysicalWorkComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UsePercentPhysicalWorkComplete");
			return (bool)((ClientObject)this).ObjectData.Properties["UsePercentPhysicalWorkComplete"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UsePercentPhysicalWorkComplete"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UsePercentPhysicalWorkComplete", (object)value));
			}
		}
	}

	[Remote]
	public string Work
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Work");
			return (string)((ClientObject)this).ObjectData.Properties["Work"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Work"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Work", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["WorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WorkTimeSpan", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DraftTask(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override void InitNonPropertyFieldFromJson(string peekedName, JsonReader reader)
	{
		KeyValuePair<string, object> keyValuePair = reader.ReadKeyValue();
		FieldValues[keyValuePair.Key] = keyValuePair.Value;
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = base.InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "ActualCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualCost"] = reader.ReadDouble();
			break;
		case "ActualFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualFinish"] = reader.ReadDateTime();
			break;
		case "ActualStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualStart"] = reader.ReadDateTime();
			break;
		case "ActualWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualWork"] = reader.ReadString();
			break;
		case "ActualWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Assignments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Assignments", (object)Assignments, reader);
			((ClientObject)Assignments).FromJson(reader);
			break;
		case "BudgetWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetWork"] = reader.ReadString();
			break;
		case "BudgetWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Calendar":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Calendar", (object)Calendar, reader);
			((ClientObject)Calendar).FromJson(reader);
			break;
		case "Completion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Completion"] = reader.ReadDateTime();
			break;
		case "ConstraintStartEnd":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ConstraintStartEnd"] = reader.ReadDateTime();
			break;
		case "ConstraintType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ConstraintType"] = reader.ReadEnum<ConstraintType>();
			break;
		case "Cost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Cost"] = reader.ReadDouble();
			break;
		case "Deadline":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Deadline"] = reader.ReadDateTime();
			break;
		case "Duration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Duration"] = reader.ReadString();
			break;
		case "DurationTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DurationTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Finish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Finish"] = reader.ReadDateTime();
			break;
		case "FinishText":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FinishText"] = reader.ReadString();
			break;
		case "FixedCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FixedCost"] = reader.ReadDouble();
			break;
		case "IsActive":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsActive"] = reader.ReadBoolean();
			break;
		case "IsEffortDriven":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsEffortDriven"] = reader.ReadBoolean();
			break;
		case "IsLockedByManager":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsLockedByManager"] = reader.ReadBoolean();
			break;
		case "IsManual":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsManual"] = reader.ReadBoolean();
			break;
		case "IsMarked":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsMarked"] = reader.ReadBoolean();
			break;
		case "IsMilestone":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsMilestone"] = reader.ReadBoolean();
			break;
		case "LevelingAdjustsAssignments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LevelingAdjustsAssignments"] = reader.ReadBoolean();
			break;
		case "LevelingCanSplit":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LevelingCanSplit"] = reader.ReadBoolean();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "OutlineLevel":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OutlineLevel"] = reader.ReadInt32();
			break;
		case "Parent":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Parent", (object)Parent, reader);
			((ClientObject)Parent).FromJson(reader);
			break;
		case "PercentComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PercentComplete"] = reader.ReadInt32();
			break;
		case "PercentPhysicalWorkComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PercentPhysicalWorkComplete"] = reader.ReadInt32();
			break;
		case "Predecessors":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Predecessors", (object)Predecessors, reader);
			((ClientObject)Predecessors).FromJson(reader);
			break;
		case "Priority":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Priority"] = reader.ReadInt32();
			break;
		case "RemainingDuration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingDuration"] = reader.ReadString();
			break;
		case "RemainingDurationTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingDurationTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Start"] = reader.ReadDateTime();
			break;
		case "StartText":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StartText"] = reader.ReadString();
			break;
		case "StatusManager":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("StatusManager", (object)StatusManager, reader);
			((ClientObject)StatusManager).FromJson(reader);
			break;
		case "Successors":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Successors", (object)Successors, reader);
			((ClientObject)Successors).FromJson(reader);
			break;
		case "TaskType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TaskType"] = reader.ReadEnum<TaskType>();
			break;
		case "UsePercentPhysicalWorkComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UsePercentPhysicalWorkComplete"] = reader.ReadBoolean();
			break;
		case "Work":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Work"] = reader.ReadString();
			break;
		case "WorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		}
		return flag;
	}

	[PseudoRemote]
	internal object GetFieldValue(string fieldName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		object value = null;
		if (FieldValues.TryGetValue(fieldName, out value))
		{
			return value;
		}
		throw new PropertyOrFieldNotInitializedException();
	}

	public override void RefreshLoad()
	{
		((ClientObject)this).RefreshLoad();
		((ClientObject)this).LoadExpandoFields();
	}

	protected override void LoadExpandoFields()
	{
		foreach (string key in FieldValues.Keys)
		{
			((ClientObject)this).Retrieve(new string[1] { key });
		}
	}

	[Remote]
	internal void SetCustomFieldValue(string fieldName, object value)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		FieldValues[fieldName] = value;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetCustomFieldValue", new object[2] { fieldName, value });
		if (context != null)
		{
			context.AddQuery(val);
		}
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
