using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.TimeSheetLine", ServerTypeId = "{826c23f5-fd62-4ffa-9236-8c3916ad1a62}")]
public class TimeSheetLine : ClientObject
{
	[Remote]
	public PublishedAssignment Assignment
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedAssignment publishedAssignment;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Assignment", out var value))
			{
				publishedAssignment = (PublishedAssignment)value;
			}
			else
			{
				publishedAssignment = new PublishedAssignment(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Assignment"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Assignment"] = publishedAssignment;
			}
			return publishedAssignment;
		}
	}

	[Remote]
	public string Comment
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Comment");
			return (string)((ClientObject)this).ObjectData.Properties["Comment"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Comment"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Comment", (object)value));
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
	public TimeSheetLineClass LineClass
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LineClass");
			return (TimeSheetLineClass)((ClientObject)this).ObjectData.Properties["LineClass"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LineClass"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LineClass", (object)value));
			}
		}
	}

	[Remote]
	public string ProjectName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProjectName");
			return (string)((ClientObject)this).ObjectData.Properties["ProjectName"];
		}
	}

	[Remote]
	public TimeSheetLineStatus Status
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Status");
			return (TimeSheetLineStatus)((ClientObject)this).ObjectData.Properties["Status"];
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
	public string TaskName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TaskName");
			return (string)((ClientObject)this).ObjectData.Properties["TaskName"];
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

	[Remote]
	public string TotalWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalWork");
			return (string)((ClientObject)this).ObjectData.Properties["TotalWork"];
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
	}

	[Remote]
	public TimeSheetValidationType ValidationType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ValidationType");
			return (TimeSheetValidationType)((ClientObject)this).ObjectData.Properties["ValidationType"];
		}
	}

	[Remote]
	public TimeSheetWorkCollection Work
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			TimeSheetWorkCollection timeSheetWorkCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Work", out var value))
			{
				timeSheetWorkCollection = (TimeSheetWorkCollection)value;
			}
			else
			{
				timeSheetWorkCollection = new TimeSheetWorkCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Work"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Work"] = timeSheetWorkCollection;
			}
			return timeSheetWorkCollection;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TimeSheetLine(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Assignment":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Assignment", (object)Assignment, reader);
			((ClientObject)Assignment).FromJson(reader);
			break;
		case "Comment":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Comment"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "LineClass":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LineClass"] = reader.ReadEnum<TimeSheetLineClass>();
			break;
		case "ProjectName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProjectName"] = reader.ReadString();
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Status"] = reader.ReadEnum<TimeSheetLineStatus>();
			break;
		case "TaskName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TaskName"] = reader.ReadString();
			break;
		case "TimeSheet":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TimeSheet", (object)TimeSheet, reader);
			((ClientObject)TimeSheet).FromJson(reader);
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
		case "ValidationType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ValidationType"] = reader.ReadEnum<TimeSheetValidationType>();
			break;
		case "Work":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Work", (object)Work, reader);
			((ClientObject)Work).FromJson(reader);
			break;
		}
		return flag;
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

	[Remote]
	public void Submit(string comment)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Submit", new object[1] { comment });
		context.AddQuery(val);
	}
}
