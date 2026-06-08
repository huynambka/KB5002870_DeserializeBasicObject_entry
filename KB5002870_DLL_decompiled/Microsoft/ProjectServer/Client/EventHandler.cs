using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EventHandler", ServerTypeId = "{9aa291cc-596f-4b0c-b54a-3965d261835f}")]
public class EventHandler : ClientObject
{
	[Remote]
	public string AssemblyName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AssemblyName");
			return (string)((ClientObject)this).ObjectData.Properties["AssemblyName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AssemblyName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AssemblyName", (object)value));
			}
		}
	}

	[Remote]
	public string ClassName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ClassName");
			return (string)((ClientObject)this).ObjectData.Properties["ClassName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ClassName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ClassName", (object)value));
			}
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
	public string EndpointUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EndpointUrl");
			return (string)((ClientObject)this).ObjectData.Properties["EndpointUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EndpointUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EndpointUrl", (object)value));
			}
		}
	}

	[Remote]
	public Event Event
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Event obj;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Event", out var value))
			{
				obj = (Event)value;
			}
			else
			{
				obj = new Event(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Event"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Event"] = obj;
			}
			return obj;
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
	public int Order
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Order");
			return (int)((ClientObject)this).ObjectData.Properties["Order"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Order"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Order", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EventHandler(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AssemblyName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AssemblyName"] = reader.ReadString();
			break;
		case "ClassName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ClassName"] = reader.ReadString();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "EndpointUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EndpointUrl"] = reader.ReadString();
			break;
		case "Event":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Event", (object)Event, reader);
			((ClientObject)Event).FromJson(reader);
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
		case "Order":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Order"] = reader.ReadInt32();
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
