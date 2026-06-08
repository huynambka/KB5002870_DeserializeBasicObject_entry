using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.TimePhase", ServerTypeId = "{da08f77a-6b33-4f26-91a4-a259405a6461}")]
public class TimePhase : ClientObject
{
	[Remote]
	public StatusAssignmentCollection Assignments
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			StatusAssignmentCollection statusAssignmentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Assignments", out var value))
			{
				statusAssignmentCollection = (StatusAssignmentCollection)value;
			}
			else
			{
				statusAssignmentCollection = new StatusAssignmentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Assignments"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Assignments"] = statusAssignmentCollection;
			}
			return statusAssignmentCollection;
		}
	}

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
	public DateTime Start
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Start");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Start"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TimePhase(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Assignments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Assignments", (object)Assignments, reader);
			((ClientObject)Assignments).FromJson(reader);
			break;
		case "End":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["End"] = reader.ReadDateTime();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Start"] = reader.ReadDateTime();
			break;
		}
		return flag;
	}
}
