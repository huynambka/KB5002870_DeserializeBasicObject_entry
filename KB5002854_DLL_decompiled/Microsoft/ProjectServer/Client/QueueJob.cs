using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.QueueJob", ServerTypeId = "{0bd5c2ee-0707-4d67-bdcc-12be1d71316a}")]
public class QueueJob : ClientObject
{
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
	public JobState JobState
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("JobState");
			return (JobState)((ClientObject)this).ObjectData.Properties["JobState"];
		}
	}

	[Remote]
	public QueueMsgType MessageType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MessageType");
			return (QueueMsgType)((ClientObject)this).ObjectData.Properties["MessageType"];
		}
	}

	[Remote]
	public int PercentComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PercentComplete");
			return (int)((ClientObject)this).ObjectData.Properties["PercentComplete"];
		}
	}

	[Remote]
	public Project Project
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Project project;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Project", out var value))
			{
				project = (Project)value;
			}
			else
			{
				project = new Project(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Project"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Project"] = project;
			}
			return project;
		}
	}

	[Remote]
	public User Submitter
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
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Submitter", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Submitter"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Submitter"] = val;
			}
			return val;
		}
	}

	[Remote]
	public TimeSpan WaitTime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WaitTime");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["WaitTime"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public QueueJob(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "JobState":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["JobState"] = reader.ReadEnum<JobState>();
			break;
		case "MessageType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MessageType"] = reader.ReadEnum<QueueMsgType>();
			break;
		case "PercentComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PercentComplete"] = reader.ReadInt32();
			break;
		case "Project":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Project", (object)Project, reader);
			((ClientObject)Project).FromJson(reader);
			break;
		case "Submitter":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Submitter", (object)Submitter, reader);
			((ClientObject)Submitter).FromJson(reader);
			break;
		case "WaitTime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WaitTime"] = reader.ReadTimeSpan();
			break;
		}
		return flag;
	}

	[Remote]
	public void Cancel()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Cancel", (object[])null);
		context.AddQuery(val);
	}
}
