using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.PublishedAssignment", ServerTypeId = "{f59471b1-0085-49e1-a31d-7a7038523ab4}")]
public class PublishedAssignment : Assignment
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
	public double BudgetedCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedCost");
			return (double)((ClientObject)this).ObjectData.Properties["BudgetedCost"];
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
	}

	[Remote]
	public TimeSpan BudgetedWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["BudgetedWorkTimeSpan"];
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
	public CostRateTableName CostRateTable
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostRateTable");
			return (CostRateTableName)((ClientObject)this).ObjectData.Properties["CostRateTable"];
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
	}

	[Remote]
	public string Delay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Delay");
			return (string)((ClientObject)this).ObjectData.Properties["Delay"];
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
	public bool IsWorkResource
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsWorkResource");
			return (bool)((ClientObject)this).ObjectData.Properties["IsWorkResource"];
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
	}

	[Remote]
	public PublishedAssignment Parent
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedAssignment publishedAssignment;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Parent", out var value))
			{
				publishedAssignment = (PublishedAssignment)value;
			}
			else
			{
				publishedAssignment = new PublishedAssignment(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Parent"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Parent"] = publishedAssignment;
			}
			return publishedAssignment;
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
	public PublishedProjectResource Resource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedProjectResource publishedProjectResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Resource", out var value))
			{
				publishedProjectResource = (PublishedProjectResource)value;
			}
			else
			{
				publishedProjectResource = new PublishedProjectResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Resource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Resource"] = publishedProjectResource;
			}
			return publishedProjectResource;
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
	}

	[Remote]
	public PublishedTask Task
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedTask publishedTask;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Task", out var value))
			{
				publishedTask = (PublishedTask)value;
			}
			else
			{
				publishedTask = new PublishedTask(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Task"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Task"] = publishedTask;
			}
			return publishedTask;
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
	public PublishedAssignment(ClientRuntimeContext context, ObjectPath objectPath)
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
}
