using System;
using System.ComponentModel;
using System.IO;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FileVersion", ServerTypeId = "{96e4bc1b-e67f-4967-9327-36b79e20aebc}")]
public class FileVersion : ClientObject
{
	[Remote]
	public string CheckInComment
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CheckInComment");
			return (string)((ClientObject)this).ObjectData.Properties["CheckInComment"];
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
	public User CreatedBy
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CreatedBy", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CreatedBy"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CreatedBy"] = user;
			}
			return user;
		}
	}

	[Remote]
	public int ID
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ID");
			return (int)((ClientObject)this).ObjectData.Properties["ID"];
		}
	}

	[Remote]
	public bool IsCurrentVersion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsCurrentVersion");
			return (bool)((ClientObject)this).ObjectData.Properties["IsCurrentVersion"];
		}
	}

	[Remote]
	public long Length
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Length");
			return (long)((ClientObject)this).ObjectData.Properties["Length"];
		}
	}

	[Remote]
	public int Size
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Size");
			return (int)((ClientObject)this).ObjectData.Properties["Size"];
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
	}

	[Remote]
	public string VersionLabel
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("VersionLabel");
			return (string)((ClientObject)this).ObjectData.Properties["VersionLabel"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FileVersion(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "CheckInComment":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CheckInComment"] = reader.ReadString();
			break;
		case "Created":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Created"] = reader.ReadDateTime();
			break;
		case "CreatedBy":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CreatedBy", (object)CreatedBy, reader);
			((ClientObject)CreatedBy).FromJson(reader);
			break;
		case "ID":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ID"] = reader.ReadInt32();
			break;
		case "IsCurrentVersion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsCurrentVersion"] = reader.ReadBoolean();
			break;
		case "Length":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Length"] = reader.ReadInt64();
			break;
		case "Size":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Size"] = reader.ReadInt32();
			break;
		case "Url":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Url"] = reader.ReadString();
			break;
		case "VersionLabel":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["VersionLabel"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public ClientResult<Stream> OpenBinaryStream()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "OpenBinaryStream", (object[])null);
		context.AddQuery(val);
		ClientResult<Stream> val2 = new ClientResult<Stream>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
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
