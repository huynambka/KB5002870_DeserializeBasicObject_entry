using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CreatablesInfo", ServerTypeId = "{9ec9b742-583b-4a15-b1e8-23c8e0d7b6df}")]
public sealed class CreatablesInfo : ClientObject
{
	[Remote]
	public bool CanCreateFolders
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCreateFolders");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCreateFolders"];
		}
	}

	[Remote]
	public bool CanCreateItems
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCreateItems");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCreateItems"];
		}
	}

	[Remote]
	public bool CanUploadFiles
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanUploadFiles");
			return (bool)((ClientObject)this).ObjectData.Properties["CanUploadFiles"];
		}
	}

	[Remote]
	public CreatableItemInfoCollection CreatablesCollection
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CreatablesCollection");
			return (CreatableItemInfoCollection)((ClientObject)this).ObjectData.Properties["CreatablesCollection"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public CreatablesInfo(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "CanCreateFolders":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCreateFolders"] = reader.ReadBoolean();
			break;
		case "CanCreateItems":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCreateItems"] = reader.ReadBoolean();
			break;
		case "CanUploadFiles":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanUploadFiles"] = reader.ReadBoolean();
			break;
		case "CreatablesCollection":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CreatablesCollection"] = reader.Read<CreatableItemInfoCollection>();
			break;
		}
		return flag;
	}
}
