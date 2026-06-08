using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.WebTemplate", ServerTypeId = "{2be10268-4be1-4b5a-850d-d06b137a9c40}")]
public class WebTemplate : ClientObject
{
	[Remote]
	public string Description
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Description");
			return (string)((ClientObject)this).ObjectData.Properties["Description"];
		}
	}

	[Remote]
	public string DisplayCategory
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisplayCategory");
			return (string)((ClientObject)this).ObjectData.Properties["DisplayCategory"];
		}
	}

	[Remote]
	public int Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (int)((ClientObject)this).ObjectData.Properties["Id"];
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
	}

	[Remote]
	public bool IsHidden
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsHidden");
			return (bool)((ClientObject)this).ObjectData.Properties["IsHidden"];
		}
	}

	[Remote]
	public bool IsRootWebOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsRootWebOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["IsRootWebOnly"];
		}
	}

	[Remote]
	public bool IsSubWebOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSubWebOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSubWebOnly"];
		}
	}

	[Remote]
	public uint Lcid
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Lcid");
			return (uint)((ClientObject)this).ObjectData.Properties["Lcid"];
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
	public string Title
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Title");
			return (string)((ClientObject)this).ObjectData.Properties["Title"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WebTemplate(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "DisplayCategory":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayCategory"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadInt32();
			break;
		case "ImageUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ImageUrl"] = reader.ReadString();
			break;
		case "IsHidden":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsHidden"] = reader.ReadBoolean();
			break;
		case "IsRootWebOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsRootWebOnly"] = reader.ReadBoolean();
			break;
		case "IsSubWebOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSubWebOnly"] = reader.ReadBoolean();
			break;
		case "Lcid":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Lcid"] = reader.ReadUInt32();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
