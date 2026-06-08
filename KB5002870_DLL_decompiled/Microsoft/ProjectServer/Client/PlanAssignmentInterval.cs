using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.PlanAssignmentInterval", ServerTypeId = "{5b910c05-3979-4777-be8b-32caef97537c}")]
public class PlanAssignmentInterval : ClientObject
{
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
	public DateTime End
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("End");
			return (DateTime)((ClientObject)this).ObjectData.Properties["End"];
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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public PlanAssignmentInterval(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "End":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["End"] = reader.ReadDateTime();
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
		}
		return flag;
	}
}
