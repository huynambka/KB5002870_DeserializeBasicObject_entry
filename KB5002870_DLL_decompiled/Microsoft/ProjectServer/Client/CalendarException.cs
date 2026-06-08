using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.CalendarException", ServerTypeId = "{f5c870df-3a46-4f7e-b38b-0f8f21f0ecff}")]
public class CalendarException : ClientObject
{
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
	public DateTime Finish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Finish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Finish"];
		}
	}

	[Remote]
	public int Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (int)((ClientObject)this).ObjectData.Properties["Id"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Id"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Id", (object)value));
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
	}

	[Remote]
	public CalendarRecurrenceDays RecurrenceDays
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RecurrenceDays");
			return (CalendarRecurrenceDays)((ClientObject)this).ObjectData.Properties["RecurrenceDays"];
		}
	}

	[Remote]
	public int RecurrenceFrequency
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RecurrenceFrequency");
			return (int)((ClientObject)this).ObjectData.Properties["RecurrenceFrequency"];
		}
	}

	[Remote]
	public int RecurrenceMonth
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RecurrenceMonth");
			return (int)((ClientObject)this).ObjectData.Properties["RecurrenceMonth"];
		}
	}

	[Remote]
	public int RecurrenceMonthDay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RecurrenceMonthDay");
			return (int)((ClientObject)this).ObjectData.Properties["RecurrenceMonthDay"];
		}
	}

	[Remote]
	public CalendarRecurrenceType RecurrenceType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RecurrenceType");
			return (CalendarRecurrenceType)((ClientObject)this).ObjectData.Properties["RecurrenceType"];
		}
	}

	[Remote]
	public CalendarRecurrenceWeek RecurrenceWeek
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RecurrenceWeek");
			return (CalendarRecurrenceWeek)((ClientObject)this).ObjectData.Properties["RecurrenceWeek"];
		}
	}

	[Remote]
	public int Shift1Finish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Shift1Finish");
			return (int)((ClientObject)this).ObjectData.Properties["Shift1Finish"];
		}
	}

	[Remote]
	public int Shift1Start
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Shift1Start");
			return (int)((ClientObject)this).ObjectData.Properties["Shift1Start"];
		}
	}

	[Remote]
	public int Shift2Finish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Shift2Finish");
			return (int)((ClientObject)this).ObjectData.Properties["Shift2Finish"];
		}
	}

	[Remote]
	public int Shift2Start
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Shift2Start");
			return (int)((ClientObject)this).ObjectData.Properties["Shift2Start"];
		}
	}

	[Remote]
	public int Shift3Finish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Shift3Finish");
			return (int)((ClientObject)this).ObjectData.Properties["Shift3Finish"];
		}
	}

	[Remote]
	public int Shift3Start
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Shift3Start");
			return (int)((ClientObject)this).ObjectData.Properties["Shift3Start"];
		}
	}

	[Remote]
	public int Shift4Finish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Shift4Finish");
			return (int)((ClientObject)this).ObjectData.Properties["Shift4Finish"];
		}
	}

	[Remote]
	public int Shift4Start
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Shift4Start");
			return (int)((ClientObject)this).ObjectData.Properties["Shift4Start"];
		}
	}

	[Remote]
	public int Shift5Finish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Shift5Finish");
			return (int)((ClientObject)this).ObjectData.Properties["Shift5Finish"];
		}
	}

	[Remote]
	public int Shift5Start
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Shift5Start");
			return (int)((ClientObject)this).ObjectData.Properties["Shift5Start"];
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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public CalendarException(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Calendar":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Calendar", (object)Calendar, reader);
			((ClientObject)Calendar).FromJson(reader);
			break;
		case "Finish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Finish"] = reader.ReadDateTime();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadInt32();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "RecurrenceDays":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RecurrenceDays"] = reader.ReadEnum<CalendarRecurrenceDays>();
			break;
		case "RecurrenceFrequency":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RecurrenceFrequency"] = reader.ReadInt32();
			break;
		case "RecurrenceMonth":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RecurrenceMonth"] = reader.ReadInt32();
			break;
		case "RecurrenceMonthDay":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RecurrenceMonthDay"] = reader.ReadInt32();
			break;
		case "RecurrenceType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RecurrenceType"] = reader.ReadEnum<CalendarRecurrenceType>();
			break;
		case "RecurrenceWeek":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RecurrenceWeek"] = reader.ReadEnum<CalendarRecurrenceWeek>();
			break;
		case "Shift1Finish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Shift1Finish"] = reader.ReadInt32();
			break;
		case "Shift1Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Shift1Start"] = reader.ReadInt32();
			break;
		case "Shift2Finish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Shift2Finish"] = reader.ReadInt32();
			break;
		case "Shift2Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Shift2Start"] = reader.ReadInt32();
			break;
		case "Shift3Finish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Shift3Finish"] = reader.ReadInt32();
			break;
		case "Shift3Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Shift3Start"] = reader.ReadInt32();
			break;
		case "Shift4Finish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Shift4Finish"] = reader.ReadInt32();
			break;
		case "Shift4Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Shift4Start"] = reader.ReadInt32();
			break;
		case "Shift5Finish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Shift5Finish"] = reader.ReadInt32();
			break;
		case "Shift5Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Shift5Start"] = reader.ReadInt32();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Start"] = reader.ReadDateTime();
			break;
		}
		return flag;
	}

	[Remote]
	public virtual void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
