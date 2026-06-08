using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.TimeSheet", ServerTypeId = "{172753f4-e546-48c5-acca-aa13d3b28c63}")]
public class TimeSheet : ClientObject
{
	[Remote]
	public string Comments
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Comments");
			return (string)((ClientObject)this).ObjectData.Properties["Comments"];
		}
	}

	[Remote]
	public User Creator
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
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Creator", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Creator"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Creator"] = val;
			}
			return val;
		}
	}

	[Remote]
	public TimeSheetEntryMode EntryMode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EntryMode");
			return (TimeSheetEntryMode)((ClientObject)this).ObjectData.Properties["EntryMode"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EntryMode"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EntryMode", (object)value));
			}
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
	public bool IsControlledByOwner
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsControlledByOwner");
			return (bool)((ClientObject)this).ObjectData.Properties["IsControlledByOwner"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsControlledByOwner"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsControlledByOwner", (object)value));
			}
		}
	}

	[Remote]
	public bool IsProcessed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsProcessed");
			return (bool)((ClientObject)this).ObjectData.Properties["IsProcessed"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsProcessed"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsProcessed", (object)value));
			}
		}
	}

	[Remote]
	public TimeSheetLineCollection Lines
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			TimeSheetLineCollection timeSheetLineCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Lines", out var value))
			{
				timeSheetLineCollection = (TimeSheetLineCollection)value;
			}
			else
			{
				timeSheetLineCollection = new TimeSheetLineCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Lines"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Lines"] = timeSheetLineCollection;
			}
			return timeSheetLineCollection;
		}
	}

	[Remote]
	public User Manager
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
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Manager", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Manager"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Manager"] = val;
			}
			return val;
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
	public TimeSheetPeriod Period
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			TimeSheetPeriod timeSheetPeriod;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Period", out var value))
			{
				timeSheetPeriod = (TimeSheetPeriod)value;
			}
			else
			{
				timeSheetPeriod = new TimeSheetPeriod(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Period"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Period"] = timeSheetPeriod;
			}
			return timeSheetPeriod;
		}
	}

	[Remote]
	public TimeSheetStatus Status
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Status");
			return (TimeSheetStatus)((ClientObject)this).ObjectData.Properties["Status"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Status"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Status", (object)value));
			}
		}
	}

	[Remote]
	public string TotalActualWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalActualWork");
			return (string)((ClientObject)this).ObjectData.Properties["TotalActualWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TotalActualWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TotalActualWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan TotalActualWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalActualWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["TotalActualWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TotalActualWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TotalActualWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public string TotalNonBillableOvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalNonBillableOvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["TotalNonBillableOvertimeWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TotalNonBillableOvertimeWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TotalNonBillableOvertimeWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan TotalNonBillableOvertimeWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalNonBillableOvertimeWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["TotalNonBillableOvertimeWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TotalNonBillableOvertimeWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TotalNonBillableOvertimeWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public string TotalNonBillableWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalNonBillableWork");
			return (string)((ClientObject)this).ObjectData.Properties["TotalNonBillableWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TotalNonBillableWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TotalNonBillableWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan TotalNonBillableWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalNonBillableWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["TotalNonBillableWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TotalNonBillableWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TotalNonBillableWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public string TotalOvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalOvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["TotalOvertimeWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TotalOvertimeWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TotalOvertimeWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan TotalOvertimeWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalOvertimeWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["TotalOvertimeWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TotalOvertimeWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TotalOvertimeWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public string TotalWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalWork");
			return (string)((ClientObject)this).ObjectData.Properties["TotalWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TotalWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TotalWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan TotalWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["TotalWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TotalWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TotalWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public byte WeekStartsOn
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WeekStartsOn");
			return (byte)((ClientObject)this).ObjectData.Properties["WeekStartsOn"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WeekStartsOn"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WeekStartsOn", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TimeSheet(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Comments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Comments"] = reader.ReadString();
			break;
		case "Creator":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Creator", (object)Creator, reader);
			((ClientObject)Creator).FromJson(reader);
			break;
		case "EntryMode":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EntryMode"] = reader.ReadEnum<TimeSheetEntryMode>();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "IsControlledByOwner":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsControlledByOwner"] = reader.ReadBoolean();
			break;
		case "IsProcessed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsProcessed"] = reader.ReadBoolean();
			break;
		case "Lines":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Lines", (object)Lines, reader);
			((ClientObject)Lines).FromJson(reader);
			break;
		case "Manager":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Manager", (object)Manager, reader);
			((ClientObject)Manager).FromJson(reader);
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "Period":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Period", (object)Period, reader);
			((ClientObject)Period).FromJson(reader);
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Status"] = reader.ReadEnum<TimeSheetStatus>();
			break;
		case "TotalActualWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalActualWork"] = reader.ReadString();
			break;
		case "TotalActualWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalActualWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "TotalNonBillableOvertimeWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalNonBillableOvertimeWork"] = reader.ReadString();
			break;
		case "TotalNonBillableOvertimeWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalNonBillableOvertimeWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "TotalNonBillableWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalNonBillableWork"] = reader.ReadString();
			break;
		case "TotalNonBillableWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalNonBillableWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "TotalOvertimeWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalOvertimeWork"] = reader.ReadString();
			break;
		case "TotalOvertimeWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalOvertimeWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "TotalWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalWork"] = reader.ReadString();
			break;
		case "TotalWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "WeekStartsOn":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WeekStartsOn"] = reader.ReadByte();
			break;
		}
		return flag;
	}

	[Remote]
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RefreshLoad();
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void Submit(string comment)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Submit", new object[1] { comment });
		context.AddQuery(val);
	}

	[Remote]
	public void Recall()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Recall", (object[])null);
		context.AddQuery(val);
	}
}
