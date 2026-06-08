using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.TimeSheetPeriod", ServerTypeId = "{a16076f0-f988-42c9-a1bd-681b06462611}")]
public class TimeSheetPeriod : ClientObject
{
	[Remote]
	public DateTime End
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("End");
			return (DateTime)((ClientObject)this).ObjectData.Properties["End"];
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
	public TimeSheet TimeSheet
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			TimeSheet timeSheet;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TimeSheet", out var value))
			{
				timeSheet = (TimeSheet)value;
			}
			else
			{
				timeSheet = new TimeSheet(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TimeSheet"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TimeSheet"] = timeSheet;
			}
			return timeSheet;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TimeSheetPeriod(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "End":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["End"] = reader.ReadDateTime();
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
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Start"] = reader.ReadDateTime();
			break;
		case "TimeSheet":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TimeSheet", (object)TimeSheet, reader);
			((ClientObject)TimeSheet).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public TimeSheet CreateTimeSheet()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new TimeSheet(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "CreateTimeSheet", (object[])null));
	}
}
