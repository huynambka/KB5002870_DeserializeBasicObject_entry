using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.StageDetailPage", ServerTypeId = "{d7235d2f-6f0b-4e9d-a7e3-292e59507386}")]
public class StageDetailPage : ClientObject
{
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
	public ProjectDetailPage Page
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ProjectDetailPage projectDetailPage;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Page", out var value))
			{
				projectDetailPage = (ProjectDetailPage)value;
			}
			else
			{
				projectDetailPage = new ProjectDetailPage(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Page"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Page"] = projectDetailPage;
			}
			return projectDetailPage;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["Page"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Page", (object)value));
			}
		}
	}

	[Remote]
	public int Position
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Position");
			return (int)((ClientObject)this).ObjectData.Properties["Position"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Position"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Position", (object)value));
			}
		}
	}

	[Remote]
	public bool RequiresAttention
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequiresAttention");
			return (bool)((ClientObject)this).ObjectData.Properties["RequiresAttention"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RequiresAttention"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RequiresAttention", (object)value));
			}
		}
	}

	[Remote]
	public Stage Stage
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Stage stage;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Stage", out var value))
			{
				stage = (Stage)value;
			}
			else
			{
				stage = new Stage(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Stage"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Stage"] = stage;
			}
			return stage;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public StageDetailPage(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Page":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Page", (object)Page, reader);
			((ClientObject)Page).FromJson(reader);
			break;
		case "Position":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Position"] = reader.ReadInt32();
			break;
		case "RequiresAttention":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequiresAttention"] = reader.ReadBoolean();
			break;
		case "Stage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Stage", (object)Stage, reader);
			((ClientObject)Stage).FromJson(reader);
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
