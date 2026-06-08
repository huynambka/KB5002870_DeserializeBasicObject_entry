using System.ComponentModel;
using Microsoft.SharePoint.Client.Utilities;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Principal", ServerTypeId = "{8a76e712-17a1-4a40-b2df-cca7c060d78f}")]
public class Principal : ClientObject
{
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
	public bool IsHiddenInUI
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsHiddenInUI");
			return (bool)((ClientObject)this).ObjectData.Properties["IsHiddenInUI"];
		}
	}

	[Remote]
	public string LoginName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LoginName");
			return (string)((ClientObject)this).ObjectData.Properties["LoginName"];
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
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["Title"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Title", (object)value));
			}
		}
	}

	[Remote]
	public PrincipalType PrincipalType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PrincipalType");
			return (PrincipalType)((ClientObject)this).ObjectData.Properties["PrincipalType"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Principal(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadInt32();
			break;
		case "IsHiddenInUI":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsHiddenInUI"] = reader.ReadBoolean();
			break;
		case "LoginName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LoginName"] = reader.ReadString();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "PrincipalType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PrincipalType"] = reader.ReadEnum<PrincipalType>();
			break;
		}
		return flag;
	}
}
