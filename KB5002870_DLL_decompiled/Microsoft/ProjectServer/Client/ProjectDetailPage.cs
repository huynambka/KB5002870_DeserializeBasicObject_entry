using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ProjectDetailPage", ServerTypeId = "{a2338252-12de-4260-8c4e-82393bf11fa0}")]
public class ProjectDetailPage : ClientObject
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
	public ListItem Item
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			ListItem val;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Item", out var value))
			{
				val = (ListItem)value;
			}
			else
			{
				val = new ListItem(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Item"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Item"] = val;
			}
			return val;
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
	public ProjectDetailPageType PageType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PageType");
			return (ProjectDetailPageType)((ClientObject)this).ObjectData.Properties["PageType"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ProjectDetailPage(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Item":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Item", (object)Item, reader);
			((ClientObject)Item).FromJson(reader);
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "PageType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PageType"] = reader.ReadEnum<ProjectDetailPageType>();
			break;
		}
		return flag;
	}
}
