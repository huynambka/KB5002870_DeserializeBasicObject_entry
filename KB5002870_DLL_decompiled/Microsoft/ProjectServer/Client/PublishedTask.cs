using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.PublishedTask", ServerTypeId = "{9b8dc641-8eb1-4b21-9d3d-b9b1413c6bc8}")]
public class PublishedTask : Task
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
	}

	[Remote]
	public double ActualCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualCost");
			return (double)((ClientObject)this).ObjectData.Properties["ActualCost"];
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
	}

	[Remote]
	public DateTime ActualStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ActualStart"];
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
	}

	[Remote]
	public TimeSpan ActualWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ActualWorkTimeSpan"];
		}
	}

	[Remote]
	public PublishedAssignmentCollection Assignments
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedAssignmentCollection publishedAssignmentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Assignments", out var value))
			{
				publishedAssignmentCollection = (PublishedAssignmentCollection)value;
			}
			else
			{
				publishedAssignmentCollection = new PublishedAssignmentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Assignments"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Assignments"] = publishedAssignmentCollection;
			}
			return publishedAssignmentCollection;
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
	}

	[Remote]
	public TimeSpan BudgetWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["BudgetWorkTimeSpan"];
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
	}

	[Remote]
	public DateTime Completion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Completion");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Completion"];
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
	}

	[Remote]
	public ConstraintType ConstraintType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ConstraintType");
			return (ConstraintType)((ClientObject)this).ObjectData.Properties["ConstraintType"];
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
	}

	[Remote]
	public DateTime Deadline
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Deadline");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Deadline"];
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
	}

	[Remote]
	public TimeSpan DurationTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DurationTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["DurationTimeSpan"];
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
	}

	[Remote]
	public string FinishText
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FinishText");
			return (string)((ClientObject)this).ObjectData.Properties["FinishText"];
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
	}

	[Remote]
	public bool IsActive
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsActive");
			return (bool)((ClientObject)this).ObjectData.Properties["IsActive"];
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
	}

	[Remote]
	public bool IsLockedByManager
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsLockedByManager");
			return (bool)((ClientObject)this).ObjectData.Properties["IsLockedByManager"];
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
	}

	[Remote]
	public bool IsMarked
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsMarked");
			return (bool)((ClientObject)this).ObjectData.Properties["IsMarked"];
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
	}

	[Remote]
	public bool LevelingAdjustsAssignments
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LevelingAdjustsAssignments");
			return (bool)((ClientObject)this).ObjectData.Properties["LevelingAdjustsAssignments"];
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
	}

	[Remote]
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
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
	}

	[Remote]
	public PublishedTask Parent
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedTask publishedTask;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Parent", out var value))
			{
				publishedTask = (PublishedTask)value;
			}
			else
			{
				publishedTask = new PublishedTask(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Parent"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Parent"] = publishedTask;
			}
			return publishedTask;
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
	}

	[Remote]
	public int PercentPhysicalWorkComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PercentPhysicalWorkComplete");
			return (int)((ClientObject)this).ObjectData.Properties["PercentPhysicalWorkComplete"];
		}
	}

	[Remote]
	public PublishedTaskLinkCollection Predecessors
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedTaskLinkCollection publishedTaskLinkCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Predecessors", out var value))
			{
				publishedTaskLinkCollection = (PublishedTaskLinkCollection)value;
			}
			else
			{
				publishedTaskLinkCollection = new PublishedTaskLinkCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Predecessors"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Predecessors"] = publishedTaskLinkCollection;
			}
			return publishedTaskLinkCollection;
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
	}

	[Remote]
	public string RemainingDuration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingDuration");
			return (string)((ClientObject)this).ObjectData.Properties["RemainingDuration"];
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
	}

	[Remote]
	public DateTime Start
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Start");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Start"];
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
	}

	[Remote]
	public PublishedTaskLinkCollection Successors
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedTaskLinkCollection publishedTaskLinkCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Successors", out var value))
			{
				publishedTaskLinkCollection = (PublishedTaskLinkCollection)value;
			}
			else
			{
				publishedTaskLinkCollection = new PublishedTaskLinkCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Successors"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Successors"] = publishedTaskLinkCollection;
			}
			return publishedTaskLinkCollection;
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
	}

	[Remote]
	public bool UsePercentPhysicalWorkComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UsePercentPhysicalWorkComplete");
			return (bool)((ClientObject)this).ObjectData.Properties["UsePercentPhysicalWorkComplete"];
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
	}

	[Remote]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["WorkTimeSpan"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public PublishedTask(ClientRuntimeContext context, ObjectPath objectPath)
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
}
