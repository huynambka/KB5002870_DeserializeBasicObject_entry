using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.DraftTaskLink", ServerTypeId = "{cd90b992-1932-4c4c-a4d8-299b9f9ed079}")]
public class DraftTaskLink : TaskLink
{
	[Remote]
	public DependencyType DependencyType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DependencyType");
			return (DependencyType)((ClientObject)this).ObjectData.Properties["DependencyType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DependencyType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DependencyType", (object)value));
			}
		}
	}

	[Remote]
	public DraftTask End
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftTask draftTask;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("End", out var value))
			{
				draftTask = (DraftTask)value;
			}
			else
			{
				draftTask = new DraftTask(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "End"));
				((ClientObject)this).ObjectData.ClientObjectProperties["End"] = draftTask;
			}
			return draftTask;
		}
	}

	[Remote]
	public string LinkLagDuration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LinkLagDuration");
			return (string)((ClientObject)this).ObjectData.Properties["LinkLagDuration"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LinkLagDuration"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LinkLagDuration", (object)value));
			}
		}
	}

	[Remote]
	public Guid PredecessorTaskId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PredecessorTaskId");
			return (Guid)((ClientObject)this).ObjectData.Properties["PredecessorTaskId"];
		}
	}

	[Remote]
	public DraftTask Start
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftTask draftTask;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Start", out var value))
			{
				draftTask = (DraftTask)value;
			}
			else
			{
				draftTask = new DraftTask(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Start"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Start"] = draftTask;
			}
			return draftTask;
		}
	}

	[Remote]
	public Guid SuccessorTaskId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SuccessorTaskId");
			return (Guid)((ClientObject)this).ObjectData.Properties["SuccessorTaskId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DraftTaskLink(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = base.InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "DependencyType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DependencyType"] = reader.ReadEnum<DependencyType>();
			break;
		case "End":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("End", (object)End, reader);
			((ClientObject)End).FromJson(reader);
			break;
		case "LinkLagDuration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LinkLagDuration"] = reader.ReadString();
			break;
		case "PredecessorTaskId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PredecessorTaskId"] = reader.ReadGuid();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Start", (object)Start, reader);
			((ClientObject)Start).FromJson(reader);
			break;
		case "SuccessorTaskId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SuccessorTaskId"] = reader.ReadGuid();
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
