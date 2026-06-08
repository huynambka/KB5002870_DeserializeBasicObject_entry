using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.WebInformation", ServerTypeId = "{f847686b-8e42-401c-88e4-b5ed4261a788}")]
public class WebInformation : ClientObject
{
	[Remote]
	public short Configuration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Configuration");
			return (short)((ClientObject)this).ObjectData.Properties["Configuration"];
		}
	}

	[Remote]
	public DateTime Created
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Created");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Created"];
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
	public uint Language
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Language");
			return (uint)((ClientObject)this).ObjectData.Properties["Language"];
		}
	}

	[Remote]
	public DateTime LastItemModifiedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastItemModifiedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastItemModifiedDate"];
		}
	}

	[Remote]
	public DateTime LastItemUserModifiedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastItemUserModifiedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastItemUserModifiedDate"];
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
	public string Title
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Title");
			return (string)((ClientObject)this).ObjectData.Properties["Title"];
		}
	}

	[Remote]
	public string WebTemplate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebTemplate");
			return (string)((ClientObject)this).ObjectData.Properties["WebTemplate"];
		}
	}

	[Remote]
	public int WebTemplateId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebTemplateId");
			return (int)((ClientObject)this).ObjectData.Properties["WebTemplateId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WebInformation(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Configuration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Configuration"] = reader.ReadInt16();
			break;
		case "Created":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Created"] = reader.ReadDateTime();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "Language":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Language"] = reader.ReadUInt32();
			break;
		case "LastItemModifiedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastItemModifiedDate"] = reader.ReadDateTime();
			break;
		case "LastItemUserModifiedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastItemUserModifiedDate"] = reader.ReadDateTime();
			break;
		case "ServerRelativeUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"] = reader.ReadString();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "WebTemplate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebTemplate"] = reader.ReadString();
			break;
		case "WebTemplateId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebTemplateId"] = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
