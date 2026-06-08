using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.Event", ServerTypeId = "{93368f3b-bf66-4eb6-89cb-b0118f42d4b0}")]
public class Event : ClientObject
{
	[Remote]
	public string EventName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EventName");
			return (string)((ClientObject)this).ObjectData.Properties["EventName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EventName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EventName", (object)value));
			}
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
	}

	[Remote]
	public string SourceName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SourceName");
			return (string)((ClientObject)this).ObjectData.Properties["SourceName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SourceName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SourceName", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Event(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "EventName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EventName"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadInt32();
			break;
		case "SourceName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SourceName"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
