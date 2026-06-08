using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.StageCustomField", ServerTypeId = "{c2b6a35d-b90b-4396-bb02-db8e34966013}")]
public class StageCustomField : ClientObject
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
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
	}

	[Remote]
	public bool ReadOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReadOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["ReadOnly"];
		}
	}

	[Remote]
	public bool Required
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Required");
			return (bool)((ClientObject)this).ObjectData.Properties["Required"];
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
	public StageCustomField(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "ReadOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReadOnly"] = reader.ReadBoolean();
			break;
		case "Required":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Required"] = reader.ReadBoolean();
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
