using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RecycleBinItem", ServerTypeId = "{5ebf462e-9e9a-440c-992b-abbb3916563d}")]
public sealed class RecycleBinItem : ClientObject
{
	[Remote]
	public User Author
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Author", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Author"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Author"] = user;
			}
			return user;
		}
	}

	[Remote]
	public string AuthorEmail
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AuthorEmail");
			return (string)((ClientObject)this).ObjectData.Properties["AuthorEmail"];
		}
	}

	[Remote]
	public string AuthorName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AuthorName");
			return (string)((ClientObject)this).ObjectData.Properties["AuthorName"];
		}
	}

	[Remote]
	public User DeletedBy
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("DeletedBy", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "DeletedBy"));
				((ClientObject)this).ObjectData.ClientObjectProperties["DeletedBy"] = user;
			}
			return user;
		}
	}

	[Remote]
	public string DeletedByEmail
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DeletedByEmail");
			return (string)((ClientObject)this).ObjectData.Properties["DeletedByEmail"];
		}
	}

	[Remote]
	public string DeletedByName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DeletedByName");
			return (string)((ClientObject)this).ObjectData.Properties["DeletedByName"];
		}
	}

	[Remote]
	public DateTime DeletedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DeletedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["DeletedDate"];
		}
	}

	[Remote]
	public string DeletedDateLocalFormatted
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DeletedDateLocalFormatted");
			return (string)((ClientObject)this).ObjectData.Properties["DeletedDateLocalFormatted"];
		}
	}

	[Remote]
	public string DirName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DirName");
			return (string)((ClientObject)this).ObjectData.Properties["DirName"];
		}
	}

	[Remote]
	public ResourcePath DirNamePath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DirNamePath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["DirNamePath"];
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
	public RecycleBinItemState ItemState
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ItemState");
			return (RecycleBinItemState)((ClientObject)this).ObjectData.Properties["ItemState"];
		}
	}

	[Remote]
	public RecycleBinItemType ItemType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ItemType");
			return (RecycleBinItemType)((ClientObject)this).ObjectData.Properties["ItemType"];
		}
	}

	[Remote]
	public string LeafName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LeafName");
			return (string)((ClientObject)this).ObjectData.Properties["LeafName"];
		}
	}

	[Remote]
	public ResourcePath LeafNamePath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LeafNamePath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["LeafNamePath"];
		}
	}

	[Remote]
	public long Size
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Size");
			return (long)((ClientObject)this).ObjectData.Properties["Size"];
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
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public RecycleBinItem(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Author":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Author", (object)Author, reader);
			((ClientObject)Author).FromJson(reader);
			break;
		case "AuthorEmail":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AuthorEmail"] = reader.ReadString();
			break;
		case "AuthorName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AuthorName"] = reader.ReadString();
			break;
		case "DeletedBy":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("DeletedBy", (object)DeletedBy, reader);
			((ClientObject)DeletedBy).FromJson(reader);
			break;
		case "DeletedByEmail":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DeletedByEmail"] = reader.ReadString();
			break;
		case "DeletedByName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DeletedByName"] = reader.ReadString();
			break;
		case "DeletedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DeletedDate"] = reader.ReadDateTime();
			break;
		case "DeletedDateLocalFormatted":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DeletedDateLocalFormatted"] = reader.ReadString();
			break;
		case "DirName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DirName"] = reader.ReadString();
			break;
		case "DirNamePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DirNamePath"] = reader.Read<ResourcePath>();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "ItemState":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemState"] = reader.ReadEnum<RecycleBinItemState>();
			break;
		case "ItemType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemType"] = reader.ReadEnum<RecycleBinItemType>();
			break;
		case "LeafName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LeafName"] = reader.ReadString();
			break;
		case "LeafNamePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LeafNamePath"] = reader.Read<ResourcePath>();
			break;
		case "Size":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Size"] = reader.ReadInt64();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public void MoveToSecondStage()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "MoveToSecondStage", (object[])null);
		context.AddQuery(val);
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

	[Remote]
	public void Restore()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Restore", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
