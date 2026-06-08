using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client.Workflow;

[ScriptType("SP.Workflow.WorkflowTemplate", ServerTypeId = "{36de6dbb-60d6-4131-b47f-e895798e1e93}")]
public sealed class WorkflowTemplate : ClientObject
{
	[Remote]
	public bool AllowManual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowManual");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowManual"];
		}
	}

	[Remote]
	public string AssociationUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AssociationUrl");
			return (string)((ClientObject)this).ObjectData.Properties["AssociationUrl"];
		}
	}

	[Remote]
	public bool AutoStartChange
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AutoStartChange");
			return (bool)((ClientObject)this).ObjectData.Properties["AutoStartChange"];
		}
	}

	[Remote]
	public bool AutoStartCreate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AutoStartCreate");
			return (bool)((ClientObject)this).ObjectData.Properties["AutoStartCreate"];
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
	public bool IsDeclarative
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsDeclarative");
			return (bool)((ClientObject)this).ObjectData.Properties["IsDeclarative"];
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
	public BasePermissions PermissionsManual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PermissionsManual");
			return (BasePermissions)((ClientObject)this).ObjectData.Properties["PermissionsManual"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WorkflowTemplate(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AllowManual":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowManual"] = reader.ReadBoolean();
			break;
		case "AssociationUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AssociationUrl"] = reader.ReadString();
			break;
		case "AutoStartChange":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AutoStartChange"] = reader.ReadBoolean();
			break;
		case "AutoStartCreate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AutoStartCreate"] = reader.ReadBoolean();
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
		case "IsDeclarative":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsDeclarative"] = reader.ReadBoolean();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "PermissionsManual":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PermissionsManual"] = reader.Read<BasePermissions>();
			break;
		}
		return flag;
	}
}
