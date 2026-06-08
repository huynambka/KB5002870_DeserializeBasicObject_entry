using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListItemVersion", ServerTypeId = "{79840421-ed80-46f7-a6a5-00ee62576e15}")]
public sealed class ListItemVersion : ClientObject
{
	public Dictionary<string, object> FieldValues
	{
		get
		{
			Dictionary<string, object> dictionary = null;
			object value = null;
			if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("$m_dict", out value))
			{
				dictionary = value as Dictionary<string, object>;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
				((ClientObject)this).ObjectData.MethodReturnObjects["$m_dict"] = dictionary;
			}
			return dictionary;
		}
	}

	public object this[string fieldName]
	{
		[PseudoRemote(Name = "GetFieldValue")]
		get
		{
			return GetFieldValue(fieldName);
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
	public FieldCollection Fields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FieldCollection fieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Fields", out var value))
			{
				fieldCollection = (FieldCollection)value;
			}
			else
			{
				fieldCollection = new FieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Fields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Fields"] = fieldCollection;
			}
			return fieldCollection;
		}
	}

	[Remote]
	public FileVersion FileVersion
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FileVersion fileVersion;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("FileVersion", out var value))
			{
				fileVersion = (FileVersion)value;
			}
			else
			{
				fileVersion = new FileVersion(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "FileVersion"));
				((ClientObject)this).ObjectData.ClientObjectProperties["FileVersion"] = fileVersion;
			}
			return fileVersion;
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
	public int VersionId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("VersionId");
			return (int)((ClientObject)this).ObjectData.Properties["VersionId"];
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
	public ListItemVersion(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override void InitNonPropertyFieldFromJson(string peekedName, JsonReader reader)
	{
		KeyValuePair<string, object> keyValuePair = reader.ReadKeyValue();
		FieldValues[keyValuePair.Key] = keyValuePair.Value;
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
		case "Fields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Fields", (object)Fields, reader);
			((ClientObject)Fields).FromJson(reader);
			break;
		case "FileVersion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("FileVersion", (object)FileVersion, reader);
			((ClientObject)FileVersion).FromJson(reader);
			break;
		case "IsCurrentVersion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsCurrentVersion"] = reader.ReadBoolean();
			break;
		case "VersionId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["VersionId"] = reader.ReadInt32();
			break;
		case "VersionLabel":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["VersionLabel"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[PseudoRemote]
	internal object GetFieldValue(string fieldName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		object value = null;
		if (FieldValues.TryGetValue(fieldName, out value))
		{
			return value;
		}
		throw new PropertyOrFieldNotInitializedException();
	}

	public override void RefreshLoad()
	{
		((ClientObject)this).RefreshLoad();
		((ClientObject)this).LoadExpandoFields();
	}

	protected override void LoadExpandoFields()
	{
		foreach (string key in FieldValues.Keys)
		{
			((ClientObject)this).Retrieve(new string[1] { key });
		}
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
