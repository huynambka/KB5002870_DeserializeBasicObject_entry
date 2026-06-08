using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.StatusTask", ServerTypeId = "{cfadbef1-75e7-4a58-a7c8-9d5fd7de8ebf}")]
public class StatusTask : ClientObject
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
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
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
	public string Overtime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Overtime");
			return (string)((ClientObject)this).ObjectData.Properties["Overtime"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Overtime"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Overtime", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan OvertimeTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["OvertimeTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OvertimeTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OvertimeTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public short PercentComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PercentComplete");
			return (short)((ClientObject)this).ObjectData.Properties["PercentComplete"];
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
	public short PercentWorkComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PercentWorkComplete");
			return (short)((ClientObject)this).ObjectData.Properties["PercentWorkComplete"];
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
	public short PhysicalPercentComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PhysicalPercentComplete");
			return (short)((ClientObject)this).ObjectData.Properties["PhysicalPercentComplete"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PhysicalPercentComplete"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PhysicalPercentComplete", (object)value));
			}
		}
	}

	[Remote]
	public Guid ProjectTaskId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProjectTaskId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ProjectTaskId"];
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
	public string RemainingOvertime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingOvertime");
			return (string)((ClientObject)this).ObjectData.Properties["RemainingOvertime"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingOvertime"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingOvertime", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan RemainingOvertimeTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingOvertimeTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RemainingOvertimeTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingOvertimeTimeSpan", (object)value));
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
	public DateTime Resume
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Resume");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Resume"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Resume"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Resume", (object)value));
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
	public StatusTask(ClientRuntimeContext context, ObjectPath objectPath)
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
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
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
		case "CustomFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CustomFields", (object)CustomFields, reader);
			((ClientObject)CustomFields).FromJson(reader);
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
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "Overtime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Overtime"] = reader.ReadString();
			break;
		case "OvertimeTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "PercentComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PercentComplete"] = reader.ReadInt16();
			break;
		case "PercentWorkComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PercentWorkComplete"] = reader.ReadInt16();
			break;
		case "PhysicalPercentComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PhysicalPercentComplete"] = reader.ReadInt16();
			break;
		case "ProjectTaskId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProjectTaskId"] = reader.ReadGuid();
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
		case "RemainingOvertime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingOvertime"] = reader.ReadString();
			break;
		case "RemainingOvertimeTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeTimeSpan"] = reader.ReadTimeSpan();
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
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Start"] = reader.ReadDateTime();
			break;
		case "StatusManager":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("StatusManager", (object)StatusManager, reader);
			((ClientObject)StatusManager).FromJson(reader);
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
