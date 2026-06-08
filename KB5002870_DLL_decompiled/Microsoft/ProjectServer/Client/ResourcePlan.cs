using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ResourcePlan", ServerTypeId = "{bc48b6f5-3436-4e16-8d29-f1f8872b878b}")]
public class ResourcePlan : ClientObject
{
	[Remote]
	public PlanAssignmentCollection Assignments
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PlanAssignmentCollection planAssignmentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Assignments", out var value))
			{
				planAssignmentCollection = (PlanAssignmentCollection)value;
			}
			else
			{
				planAssignmentCollection = new PlanAssignmentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Assignments"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Assignments"] = planAssignmentCollection;
			}
			return planAssignmentCollection;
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
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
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
	public DateTime UtilizationDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UtilizationDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["UtilizationDate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UtilizationDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UtilizationDate", (object)value));
			}
		}
	}

	[Remote]
	public UtilizationType UtilizationType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UtilizationType");
			return (UtilizationType)((ClientObject)this).ObjectData.Properties["UtilizationType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UtilizationType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UtilizationType", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ResourcePlan(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Start"] = reader.ReadDateTime();
			break;
		case "UtilizationDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UtilizationDate"] = reader.ReadDateTime();
			break;
		case "UtilizationType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UtilizationType"] = reader.ReadEnum<UtilizationType>();
			break;
		}
		return flag;
	}

	[Remote]
	public QueueJob Update()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new QueueJob(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Update", (object[])null));
	}

	[Remote]
	public QueueJob Publish()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new QueueJob(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Publish", (object[])null));
	}

	[Remote]
	public QueueJob ForceCheckIn()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new QueueJob(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "ForceCheckIn", (object[])null));
	}

	[Remote]
	public QueueJob DeleteObject()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new QueueJob(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "DeleteObject", (object[])null));
	}
}
