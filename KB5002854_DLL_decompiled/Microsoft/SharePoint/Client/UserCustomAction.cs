using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.UserCustomAction", ServerTypeId = "{232f8709-5dfd-44cf-a35b-7d8538c9336e}")]
public class UserCustomAction : ClientObject
{
	[Remote]
	public Guid ClientSideComponentId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ClientSideComponentId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ClientSideComponentId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ClientSideComponentId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ClientSideComponentId", (object)value));
			}
		}
	}

	[Remote]
	public string ClientSideComponentProperties
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ClientSideComponentProperties");
			return (string)((ClientObject)this).ObjectData.Properties["ClientSideComponentProperties"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ClientSideComponentProperties"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ClientSideComponentProperties", (object)value));
			}
		}
	}

	[Remote]
	public string CommandUIExtension
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CommandUIExtension");
			return (string)((ClientObject)this).ObjectData.Properties["CommandUIExtension"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CommandUIExtension"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CommandUIExtension", (object)value));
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
	public UserResource DescriptionResource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			UserResource userResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("DescriptionResource", out var value))
			{
				userResource = (UserResource)value;
			}
			else
			{
				userResource = new UserResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "DescriptionResource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["DescriptionResource"] = userResource;
			}
			return userResource;
		}
	}

	[Remote]
	public string Group
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Group");
			return (string)((ClientObject)this).ObjectData.Properties["Group"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Group"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Group", (object)value));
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
	public string ImageUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ImageUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ImageUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ImageUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ImageUrl", (object)value));
			}
		}
	}

	[Remote]
	public string Location
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Location");
			return (string)((ClientObject)this).ObjectData.Properties["Location"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Location"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Location", (object)value));
			}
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
	public string RegistrationId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RegistrationId");
			return (string)((ClientObject)this).ObjectData.Properties["RegistrationId"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RegistrationId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RegistrationId", (object)value));
			}
		}
	}

	[Remote]
	public UserCustomActionRegistrationType RegistrationType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RegistrationType");
			return (UserCustomActionRegistrationType)((ClientObject)this).ObjectData.Properties["RegistrationType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RegistrationType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RegistrationType", (object)value));
			}
		}
	}

	[Remote]
	public BasePermissions Rights
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Rights");
			return (BasePermissions)((ClientObject)this).ObjectData.Properties["Rights"];
		}
		set
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value == null)
			{
				throw ClientUtility.CreateArgumentNullException("value");
			}
			((ClientObject)this).ObjectData.Properties["Rights"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Rights", (object)value));
			}
		}
	}

	[Remote]
	public UserCustomActionScope Scope
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Scope");
			return (UserCustomActionScope)((ClientObject)this).ObjectData.Properties["Scope"];
		}
	}

	[Remote]
	public string ScriptBlock
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScriptBlock");
			return (string)((ClientObject)this).ObjectData.Properties["ScriptBlock"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ScriptBlock"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ScriptBlock", (object)value));
			}
		}
	}

	[Remote]
	public string ScriptSrc
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScriptSrc");
			return (string)((ClientObject)this).ObjectData.Properties["ScriptSrc"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ScriptSrc"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ScriptSrc", (object)value));
			}
		}
	}

	[Remote]
	public int Sequence
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Sequence");
			return (int)((ClientObject)this).ObjectData.Properties["Sequence"];
		}
		set
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value < 0)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
				if (value > 65536)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["Sequence"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Sequence", (object)value));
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
	public UserResource TitleResource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			UserResource userResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TitleResource", out var value))
			{
				userResource = (UserResource)value;
			}
			else
			{
				userResource = new UserResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TitleResource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TitleResource"] = userResource;
			}
			return userResource;
		}
	}

	[Remote]
	public string Url
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Url");
			return (string)((ClientObject)this).ObjectData.Properties["Url"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Url"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Url", (object)value));
			}
		}
	}

	[Remote]
	public string VersionOfUserCustomAction
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("VersionOfUserCustomAction");
			return (string)((ClientObject)this).ObjectData.Properties["VersionOfUserCustomAction"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public UserCustomAction(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ClientSideComponentId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ClientSideComponentId"] = reader.ReadGuid();
			break;
		case "ClientSideComponentProperties":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ClientSideComponentProperties"] = reader.ReadString();
			break;
		case "CommandUIExtension":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CommandUIExtension"] = reader.ReadString();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "DescriptionResource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("DescriptionResource", (object)DescriptionResource, reader);
			((ClientObject)DescriptionResource).FromJson(reader);
			break;
		case "Group":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Group"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "ImageUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ImageUrl"] = reader.ReadString();
			break;
		case "Location":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Location"] = reader.ReadString();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "RegistrationId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RegistrationId"] = reader.ReadString();
			break;
		case "RegistrationType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RegistrationType"] = reader.ReadEnum<UserCustomActionRegistrationType>();
			break;
		case "Rights":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Rights"] = reader.Read<BasePermissions>();
			break;
		case "Scope":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Scope"] = reader.ReadEnum<UserCustomActionScope>();
			break;
		case "ScriptBlock":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ScriptBlock"] = reader.ReadString();
			break;
		case "ScriptSrc":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ScriptSrc"] = reader.ReadString();
			break;
		case "Sequence":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Sequence"] = reader.ReadInt32();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "TitleResource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TitleResource", (object)TitleResource, reader);
			((ClientObject)TitleResource).FromJson(reader);
			break;
		case "Url":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Url"] = reader.ReadString();
			break;
		case "VersionOfUserCustomAction":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["VersionOfUserCustomAction"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public virtual void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RefreshLoad();
	}

	[Remote]
	public virtual void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
