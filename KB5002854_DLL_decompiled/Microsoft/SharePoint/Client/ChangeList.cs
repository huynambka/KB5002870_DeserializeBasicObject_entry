using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeList", ServerTypeId = "{d3ef3368-ff71-4de1-867c-19693c781587}")]
public sealed class ChangeList : Change
{
	[Remote]
	public ListTemplateType BaseTemplate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaseTemplate");
			return (ListTemplateType)((ClientObject)this).ObjectData.Properties["BaseTemplate"];
		}
	}

	[Remote]
	public User Creator
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Creator", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Creator"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Creator"] = user;
			}
			return user;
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
	public bool Hidden
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Hidden");
			return (bool)((ClientObject)this).ObjectData.Properties["Hidden"];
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
	public string RootFolderUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RootFolderUrl");
			return (string)((ClientObject)this).ObjectData.Properties["RootFolderUrl"];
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
	public Guid WebId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebId");
			return (Guid)((ClientObject)this).ObjectData.Properties["WebId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ChangeList(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "BaseTemplate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaseTemplate"] = reader.ReadEnum<ListTemplateType>();
			break;
		case "Creator":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Creator", (object)Creator, reader);
			((ClientObject)Creator).FromJson(reader);
			break;
		case "Editor":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Editor"] = reader.ReadString();
			break;
		case "Hidden":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Hidden"] = reader.ReadBoolean();
			break;
		case "ListId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListId"] = reader.ReadGuid();
			break;
		case "RootFolderUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RootFolderUrl"] = reader.ReadString();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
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
