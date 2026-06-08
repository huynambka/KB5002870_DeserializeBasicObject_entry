using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Alert", ServerTypeId = "{004daa6c-acc5-48fc-877a-2604a2cb3358}")]
public sealed class Alert : ClientObject
{
	[Remote]
	public AlertFrequency AlertFrequency
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AlertFrequency");
			return (AlertFrequency)((ClientObject)this).ObjectData.Properties["AlertFrequency"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AlertFrequency"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AlertFrequency", (object)value));
			}
		}
	}

	[Remote]
	public string AlertTemplateName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AlertTemplateName");
			return (string)((ClientObject)this).ObjectData.Properties["AlertTemplateName"];
		}
	}

	[Remote]
	public DateTime AlertTime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AlertTime");
			return (DateTime)((ClientObject)this).ObjectData.Properties["AlertTime"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AlertTime"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AlertTime", (object)value));
			}
		}
	}

	[Remote]
	public AlertType AlertType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AlertType");
			return (AlertType)((ClientObject)this).ObjectData.Properties["AlertType"];
		}
	}

	[Remote]
	public PropertyValues AllProperties
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PropertyValues propertyValues;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AllProperties", out var value))
			{
				propertyValues = (PropertyValues)value;
			}
			else
			{
				propertyValues = new PropertyValues(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AllProperties"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AllProperties"] = propertyValues;
			}
			return propertyValues;
		}
	}

	[Remote]
	public bool AlwaysNotify
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AlwaysNotify");
			return (bool)((ClientObject)this).ObjectData.Properties["AlwaysNotify"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AlwaysNotify"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AlwaysNotify", (object)value));
			}
		}
	}

	[Remote]
	public AlertDeliveryChannel DeliveryChannels
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DeliveryChannels");
			return (AlertDeliveryChannel)((ClientObject)this).ObjectData.Properties["DeliveryChannels"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DeliveryChannels"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DeliveryChannels", (object)value));
			}
		}
	}

	[Remote]
	public AlertEventType EventType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EventType");
			return (AlertEventType)((ClientObject)this).ObjectData.Properties["EventType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EventType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EventType", (object)value));
			}
		}
	}

	[Remote]
	public string Filter
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Filter");
			return (string)((ClientObject)this).ObjectData.Properties["Filter"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Filter"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Filter", (object)value));
			}
		}
	}

	[Remote]
	public Guid ID
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ID");
			return (Guid)((ClientObject)this).ObjectData.Properties["ID"];
		}
	}

	[Remote]
	public ListItem Item
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ListItem listItem;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Item", out var value))
			{
				listItem = (ListItem)value;
			}
			else
			{
				listItem = new ListItem(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Item"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Item"] = listItem;
			}
			return listItem;
		}
	}

	[Remote]
	public int ItemID
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ItemID");
			return (int)((ClientObject)this).ObjectData.Properties["ItemID"];
		}
	}

	[Remote]
	public List List
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			List list;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("List", out var value))
			{
				list = (List)value;
			}
			else
			{
				list = new List(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "List"));
				((ClientObject)this).ObjectData.ClientObjectProperties["List"] = list;
			}
			return list;
		}
	}

	[Remote]
	public Guid ListID
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListID");
			return (Guid)((ClientObject)this).ObjectData.Properties["ListID"];
		}
	}

	[Remote]
	public string ListUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ListUrl"];
		}
	}

	[Remote]
	public IDictionary<string, string> Properties
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Properties");
			return (IDictionary<string, string>)((ClientObject)this).ObjectData.Properties["Properties"];
		}
	}

	[Remote]
	public AlertStatus Status
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Status");
			return (AlertStatus)((ClientObject)this).ObjectData.Properties["Status"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Status"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Status", (object)value));
			}
		}
	}

	[Remote]
	public string Title
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Title");
			return (string)((ClientObject)this).ObjectData.Properties["Title"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Title"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Title", (object)value));
			}
		}
	}

	[Remote]
	public User User
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("User", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "User"));
				((ClientObject)this).ObjectData.ClientObjectProperties["User"] = user;
			}
			return user;
		}
	}

	[Remote]
	public int UserId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UserId");
			return (int)((ClientObject)this).ObjectData.Properties["UserId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Alert(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AlertFrequency":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AlertFrequency"] = reader.ReadEnum<AlertFrequency>();
			break;
		case "AlertTemplateName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AlertTemplateName"] = reader.ReadString();
			break;
		case "AlertTime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AlertTime"] = reader.ReadDateTime();
			break;
		case "AlertType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AlertType"] = reader.ReadEnum<AlertType>();
			break;
		case "AllProperties":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AllProperties", (object)AllProperties, reader);
			((ClientObject)AllProperties).FromJson(reader);
			break;
		case "AlwaysNotify":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AlwaysNotify"] = reader.ReadBoolean();
			break;
		case "DeliveryChannels":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DeliveryChannels"] = reader.ReadEnum<AlertDeliveryChannel>();
			break;
		case "EventType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EventType"] = reader.ReadEnum<AlertEventType>();
			break;
		case "Filter":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Filter"] = reader.ReadString();
			break;
		case "ID":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ID"] = reader.ReadGuid();
			break;
		case "Item":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Item", (object)Item, reader);
			((ClientObject)Item).FromJson(reader);
			break;
		case "ItemID":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemID"] = reader.ReadInt32();
			break;
		case "List":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("List", (object)List, reader);
			((ClientObject)List).FromJson(reader);
			break;
		case "ListID":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListID"] = reader.ReadGuid();
			break;
		case "ListUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListUrl"] = reader.ReadString();
			break;
		case "Properties":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Properties"] = reader.ReadDictionary<string>();
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Status"] = reader.ReadEnum<AlertStatus>();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "User":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("User", (object)User, reader);
			((ClientObject)User).FromJson(reader);
			break;
		case "UserId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UserId"] = reader.ReadInt32();
			break;
		}
		return flag;
	}

	[Remote]
	public void UpdateAlert()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateAlert", (object[])null);
		context.AddQuery(val);
	}
}
