using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.Stage", ServerTypeId = "{d45d3ac9-ceb1-4a08-be32-ef74573a02e9}")]
public class Stage : ClientObject
{
	[Remote]
	public StrategicImpactBehavior Behavior
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Behavior");
			return (StrategicImpactBehavior)((ClientObject)this).ObjectData.Properties["Behavior"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Behavior"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Behavior", (object)value));
			}
		}
	}

	[Remote]
	public bool CheckInRequired
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CheckInRequired");
			return (bool)((ClientObject)this).ObjectData.Properties["CheckInRequired"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CheckInRequired"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CheckInRequired", (object)value));
			}
		}
	}

	[Remote]
	public StageCustomFieldCollection CustomFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			StageCustomFieldCollection stageCustomFieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CustomFields", out var value))
			{
				stageCustomFieldCollection = (StageCustomFieldCollection)value;
			}
			else
			{
				stageCustomFieldCollection = new StageCustomFieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CustomFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CustomFields"] = stageCustomFieldCollection;
			}
			return stageCustomFieldCollection;
		}
	}

	[Remote]
	public string Description
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Description");
			return (string)((ClientObject)this).ObjectData.Properties["Description"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Description"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Description", (object)value));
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
	public Phase Phase
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Phase phase;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Phase", out var value))
			{
				phase = (Phase)value;
			}
			else
			{
				phase = new Phase(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Phase"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Phase"] = phase;
			}
			return phase;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["Phase"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Phase", (object)value));
			}
		}
	}

	[Remote]
	public StageDetailPageCollection ProjectDetailPages
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			StageDetailPageCollection stageDetailPageCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ProjectDetailPages", out var value))
			{
				stageDetailPageCollection = (StageDetailPageCollection)value;
			}
			else
			{
				stageDetailPageCollection = new StageDetailPageCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ProjectDetailPages"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ProjectDetailPages"] = stageDetailPageCollection;
			}
			return stageDetailPageCollection;
		}
	}

	[Remote]
	public string SubmitDescription
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SubmitDescription");
			return (string)((ClientObject)this).ObjectData.Properties["SubmitDescription"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SubmitDescription"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SubmitDescription", (object)value));
			}
		}
	}

	[Remote]
	public ProjectDetailPage WorkflowStatusPage
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ProjectDetailPage projectDetailPage;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("WorkflowStatusPage", out var value))
			{
				projectDetailPage = (ProjectDetailPage)value;
			}
			else
			{
				projectDetailPage = new ProjectDetailPage(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "WorkflowStatusPage"));
				((ClientObject)this).ObjectData.ClientObjectProperties["WorkflowStatusPage"] = projectDetailPage;
			}
			return projectDetailPage;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["WorkflowStatusPage"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WorkflowStatusPage", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Stage(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Behavior":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Behavior"] = reader.ReadEnum<StrategicImpactBehavior>();
			break;
		case "CheckInRequired":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CheckInRequired"] = reader.ReadBoolean();
			break;
		case "CustomFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CustomFields", (object)CustomFields, reader);
			((ClientObject)CustomFields).FromJson(reader);
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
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
		case "Phase":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Phase", (object)Phase, reader);
			((ClientObject)Phase).FromJson(reader);
			break;
		case "ProjectDetailPages":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ProjectDetailPages", (object)ProjectDetailPages, reader);
			((ClientObject)ProjectDetailPages).FromJson(reader);
			break;
		case "SubmitDescription":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SubmitDescription"] = reader.ReadString();
			break;
		case "WorkflowStatusPage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("WorkflowStatusPage", (object)WorkflowStatusPage, reader);
			((ClientObject)WorkflowStatusPage).FromJson(reader);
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
}
