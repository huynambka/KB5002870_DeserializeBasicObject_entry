using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeItem", ServerTypeId = "{3e4716ac-a622-4d48-bc14-3fecabd52e21}")]
public sealed class ChangeItem : Change
{
	[Remote]
	public SPChangeActivityType ActivityType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActivityType");
			return (SPChangeActivityType)((ClientObject)this).ObjectData.Properties["ActivityType"];
		}
	}

	[Remote]
	public ContentTypeId ContentTypeId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContentTypeId");
			return (ContentTypeId)((ClientObject)this).ObjectData.Properties["ContentTypeId"];
		}
	}

	[Remote]
	public string Editor
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Editor");
			return (string)((ClientObject)this).ObjectData.Properties["Editor"];
		}
	}

	[Remote]
	public string EditorEmailHint
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EditorEmailHint");
			return (string)((ClientObject)this).ObjectData.Properties["EditorEmailHint"];
		}
	}

	[Remote]
	public string EditorLoginName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EditorLoginName");
			return (string)((ClientObject)this).ObjectData.Properties["EditorLoginName"];
		}
	}

	[Remote]
	public FileSystemObjectType FileSystemObjectType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FileSystemObjectType");
			return (FileSystemObjectType)((ClientObject)this).ObjectData.Properties["FileSystemObjectType"];
		}
	}

	[Remote]
	public string FileType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FileType");
			return (string)((ClientObject)this).ObjectData.Properties["FileType"];
		}
	}

	[Remote]
	public string Hashtag
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Hashtag");
			return (string)((ClientObject)this).ObjectData.Properties["Hashtag"];
		}
	}

	[Remote]
	public bool Hidden
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Hidden");
			return (bool)((ClientObject)this).ObjectData.Properties["Hidden"];
		}
	}

	[Remote]
	public int ItemId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ItemId");
			return (int)((ClientObject)this).ObjectData.Properties["ItemId"];
		}
	}

	[Remote]
	public Guid ListId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ListId"];
		}
	}

	[Remote]
	public ListTemplateType ListTemplate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListTemplate");
			return (ListTemplateType)((ClientObject)this).ObjectData.Properties["ListTemplate"];
		}
	}

	[Remote]
	public string ListTitle
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListTitle");
			return (string)((ClientObject)this).ObjectData.Properties["ListTitle"];
		}
	}

	[Remote]
	public string ServerRelativeUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRelativeUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"];
		}
	}

	[Remote]
	public SharedWithUser SharedByUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SharedByUser");
			return (SharedWithUser)((ClientObject)this).ObjectData.Properties["SharedByUser"];
		}
	}

	[Remote]
	public SharedWithUserCollection SharedWithUsers
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SharedWithUsers");
			return (SharedWithUserCollection)((ClientObject)this).ObjectData.Properties["SharedWithUsers"];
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

	[Remote]
	public Guid UniqueId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UniqueId");
			return (Guid)((ClientObject)this).ObjectData.Properties["UniqueId"];
		}
	}

	[Remote]
	public Guid WebId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebId");
			return (Guid)((ClientObject)this).ObjectData.Properties["WebId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ChangeItem(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ActivityType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActivityType"] = reader.ReadEnum<SPChangeActivityType>();
			break;
		case "ContentTypeId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContentTypeId"] = reader.Read<ContentTypeId>();
			break;
		case "Editor":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Editor"] = reader.ReadString();
			break;
		case "EditorEmailHint":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EditorEmailHint"] = reader.ReadString();
			break;
		case "EditorLoginName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EditorLoginName"] = reader.ReadString();
			break;
		case "FileSystemObjectType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FileSystemObjectType"] = reader.ReadEnum<FileSystemObjectType>();
			break;
		case "FileType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FileType"] = reader.ReadString();
			break;
		case "Hashtag":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Hashtag"] = reader.ReadString();
			break;
		case "Hidden":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Hidden"] = reader.ReadBoolean();
			break;
		case "ItemId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemId"] = reader.ReadInt32();
			break;
		case "ListId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListId"] = reader.ReadGuid();
			break;
		case "ListTemplate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListTemplate"] = reader.ReadEnum<ListTemplateType>();
			break;
		case "ListTitle":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListTitle"] = reader.ReadString();
			break;
		case "ServerRelativeUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"] = reader.ReadString();
			break;
		case "SharedByUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SharedByUser"] = reader.Read<SharedWithUser>();
			break;
		case "SharedWithUsers":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SharedWithUsers"] = reader.Read<SharedWithUserCollection>();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "UniqueId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UniqueId"] = reader.ReadGuid();
			break;
		case "WebId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebId"] = reader.ReadGuid();
			break;
		}
		return flag;
	}
}
