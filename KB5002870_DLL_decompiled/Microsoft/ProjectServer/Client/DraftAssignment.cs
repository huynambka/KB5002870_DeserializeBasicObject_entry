using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.DraftAssignment", ServerTypeId = "{88e665c2-924f-4da3-a217-9a361272ca7e}")]
public class DraftAssignment : Assignment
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
	public string ActualOvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualOvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["ActualOvertimeWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualOvertimeWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualOvertimeWork", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualOvertimeWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualOvertimeWorkTimeSpan", (object)value));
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
	public double BudgetedCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedCost");
			return (double)((ClientObject)this).ObjectData.Properties["BudgetedCost"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["BudgetedCost"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "BudgetedCost", (object)value));
			}
		}
	}

	[Remote]
	public string BudgetedWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedWork");
			return (string)((ClientObject)this).ObjectData.Properties["BudgetedWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["BudgetedWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "BudgetedWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan BudgetedWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["BudgetedWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["BudgetedWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "BudgetedWorkTimeSpan", (object)value));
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
	public CostRateTableName CostRateTable
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostRateTable");
			return (CostRateTableName)((ClientObject)this).ObjectData.Properties["CostRateTable"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CostRateTable"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CostRateTable", (object)value));
			}
		}
	}

	[Remote]
	public BookingType DefaultBookingType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultBookingType");
			return (BookingType)((ClientObject)this).ObjectData.Properties["DefaultBookingType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultBookingType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultBookingType", (object)value));
			}
		}
	}

	[Remote]
	public string Delay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Delay");
			return (string)((ClientObject)this).ObjectData.Properties["Delay"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Delay"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Delay", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan DelayTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DelayTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["DelayTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DelayTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DelayTimeSpan", (object)value));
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
	public bool IsWorkResource
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsWorkResource");
			return (bool)((ClientObject)this).ObjectData.Properties["IsWorkResource"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsWorkResource"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsWorkResource", (object)value));
			}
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
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OvertimeWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OvertimeWork", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OvertimeWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OvertimeWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public User Owner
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
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Owner", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Owner"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Owner"] = val;
			}
			return val;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["Owner"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Owner", (object)value));
			}
		}
	}

	[Remote]
	public DraftAssignment Parent
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftAssignment draftAssignment;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Parent", out var value))
			{
				draftAssignment = (DraftAssignment)value;
			}
			else
			{
				draftAssignment = new DraftAssignment(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Parent"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Parent"] = draftAssignment;
			}
			return draftAssignment;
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PercentWorkComplete"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PercentWorkComplete", (object)value));
			}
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
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RegularWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RegularWork", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RegularWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RegularWorkTimeSpan", (object)value));
			}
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
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingOvertimeWork", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingOvertimeWorkTimeSpan", (object)value));
			}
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
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingWork", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public DraftProjectResource Resource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftProjectResource draftProjectResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Resource", out var value))
			{
				draftProjectResource = (DraftProjectResource)value;
			}
			else
			{
				draftProjectResource = new DraftProjectResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Resource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Resource"] = draftProjectResource;
			}
			return draftProjectResource;
		}
	}

	[Remote]
	public double ResourceCapacity
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ResourceCapacity");
			return (double)((ClientObject)this).ObjectData.Properties["ResourceCapacity"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ResourceCapacity"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ResourceCapacity", (object)value));
			}
		}
	}

	[Remote]
	public DraftTask Task
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftTask draftTask;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Task", out var value))
			{
				draftTask = (DraftTask)value;
			}
			else
			{
				draftTask = new DraftTask(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Task"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Task"] = draftTask;
			}
			return draftTask;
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
	public DraftAssignment(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "BudgetedCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedCost"] = reader.ReadDouble();
			break;
		case "BudgetedWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedWork"] = reader.ReadString();
			break;
		case "BudgetedWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Cost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Cost"] = reader.ReadDouble();
			break;
		case "CostRateTable":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostRateTable"] = reader.ReadEnum<CostRateTableName>();
			break;
		case "DefaultBookingType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultBookingType"] = reader.ReadEnum<BookingType>();
			break;
		case "Delay":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Delay"] = reader.ReadString();
			break;
		case "DelayTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DelayTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "IsLockedByManager":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsLockedByManager"] = reader.ReadBoolean();
			break;
		case "IsWorkResource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsWorkResource"] = reader.ReadBoolean();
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
		case "Owner":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Owner", (object)Owner, reader);
			((ClientObject)Owner).FromJson(reader);
			break;
		case "Parent":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Parent", (object)Parent, reader);
			((ClientObject)Parent).FromJson(reader);
			break;
		case "PercentWorkComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PercentWorkComplete"] = reader.ReadInt32();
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
		case "Resource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Resource", (object)Resource, reader);
			((ClientObject)Resource).FromJson(reader);
			break;
		case "ResourceCapacity":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ResourceCapacity"] = reader.ReadDouble();
			break;
		case "Task":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Task", (object)Task, reader);
			((ClientObject)Task).FromJson(reader);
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
