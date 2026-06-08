using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.Calendar", ServerTypeId = "{6f9fee8d-874f-4440-9151-b84b537cab52}")]
public class Calendar : ClientObject
{
	[Remote]
	public CalendarExceptionCollection BaseCalendarExceptions
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			CalendarExceptionCollection calendarExceptionCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("BaseCalendarExceptions", out var value))
			{
				calendarExceptionCollection = (CalendarExceptionCollection)value;
			}
			else
			{
				calendarExceptionCollection = new CalendarExceptionCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "BaseCalendarExceptions"));
				((ClientObject)this).ObjectData.ClientObjectProperties["BaseCalendarExceptions"] = calendarExceptionCollection;
			}
			return calendarExceptionCollection;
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
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public bool IsStandardCalendar
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsStandardCalendar");
			return (bool)((ClientObject)this).ObjectData.Properties["IsStandardCalendar"];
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
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Calendar(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "BaseCalendarExceptions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("BaseCalendarExceptions", (object)BaseCalendarExceptions, reader);
			((ClientObject)BaseCalendarExceptions).FromJson(reader);
			break;
		case "Created":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Created"] = reader.ReadDateTime();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "IsStandardCalendar":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsStandardCalendar"] = reader.ReadBoolean();
			break;
		case "Modified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Modified"] = reader.ReadDateTime();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public Calendar CopyTo(string name)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Calendar calendar = new Calendar(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "CopyTo", new object[1] { name }));
		((ClientObject)calendar).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)calendar).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)calendar);
		context.AddQuery((ClientAction)(object)val);
		return calendar;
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
