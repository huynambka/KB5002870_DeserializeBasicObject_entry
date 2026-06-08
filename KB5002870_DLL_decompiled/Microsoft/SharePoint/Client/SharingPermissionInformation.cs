using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SharingPermissionInformation", ServerTypeId = "{1a97a9b7-5f9f-4da3-9402-48324bcb9d9f}")]
public class SharingPermissionInformation : ClientObject
{
	[Remote]
	public bool IsDefaultPermission
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsDefaultPermission");
			return (bool)((ClientObject)this).ObjectData.Properties["IsDefaultPermission"];
		}
	}

	[Remote]
	public string PermissionDescription
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PermissionDescription");
			return (string)((ClientObject)this).ObjectData.Properties["PermissionDescription"];
		}
	}

	[Remote]
	public string PermissionId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PermissionId");
			return (string)((ClientObject)this).ObjectData.Properties["PermissionId"];
		}
	}

	[Remote]
	public SharingPermissionKind PermissionKind
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PermissionKind");
			return (SharingPermissionKind)((ClientObject)this).ObjectData.Properties["PermissionKind"];
		}
	}

	[Remote]
	public string PermissionName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PermissionName");
			return (string)((ClientObject)this).ObjectData.Properties["PermissionName"];
		}
	}

	[Remote]
	public RoleType PermissionRoleType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PermissionRoleType");
			return (RoleType)((ClientObject)this).ObjectData.Properties["PermissionRoleType"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SharingPermissionInformation(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "IsDefaultPermission":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsDefaultPermission"] = reader.ReadBoolean();
			break;
		case "PermissionDescription":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PermissionDescription"] = reader.ReadString();
			break;
		case "PermissionId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PermissionId"] = reader.ReadString();
			break;
		case "PermissionKind":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PermissionKind"] = reader.ReadEnum<SharingPermissionKind>();
			break;
		case "PermissionName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PermissionName"] = reader.ReadString();
			break;
		case "PermissionRoleType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PermissionRoleType"] = reader.ReadEnum<RoleType>();
			break;
		}
		return flag;
	}
}
