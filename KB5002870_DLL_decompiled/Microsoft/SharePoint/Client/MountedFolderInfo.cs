using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.MountedFolderInfo", ServerTypeId = "{5f2bbb09-0544-46d4-b398-33bd3962d5bf}")]
public sealed class MountedFolderInfo : ClientObject
{
	[Remote]
	public string FolderUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FolderUrl");
			return (string)((ClientObject)this).ObjectData.Properties["FolderUrl"];
		}
	}

	[Remote]
	public bool HasEditPermission
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasEditPermission");
			return (bool)((ClientObject)this).ObjectData.Properties["HasEditPermission"];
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
	public ListTemplateType ListTemplateType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListTemplateType");
			return (ListTemplateType)((ClientObject)this).ObjectData.Properties["ListTemplateType"];
		}
	}

	[Remote]
	public string ListViewUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListViewUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ListViewUrl"];
		}
	}

	[Remote]
	public string WebUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebUrl");
			return (string)((ClientObject)this).ObjectData.Properties["WebUrl"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public MountedFolderInfo(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "FolderUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FolderUrl"] = reader.ReadString();
			break;
		case "HasEditPermission":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasEditPermission"] = reader.ReadBoolean();
			break;
		case "ItemId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemId"] = reader.ReadInt32();
			break;
		case "ListTemplateType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListTemplateType"] = reader.ReadEnum<ListTemplateType>();
			break;
		case "ListViewUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListViewUrl"] = reader.ReadString();
			break;
		case "WebUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebUrl"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
