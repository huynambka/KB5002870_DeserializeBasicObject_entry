using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ObjectSharingInformationUser", ServerTypeId = "{f7b7fe66-58a7-4843-882d-99af0d97992b}")]
public class ObjectSharingInformationUser : ClientObject
{
	[Remote]
	public string CustomRoleNames
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CustomRoleNames");
			return (string)((ClientObject)this).ObjectData.Properties["CustomRoleNames"];
		}
	}

	[Remote]
	public string Department
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Department");
			return (string)((ClientObject)this).ObjectData.Properties["Department"];
		}
	}

	[Remote]
	public string Email
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Email");
			return (string)((ClientObject)this).ObjectData.Properties["Email"];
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
	public bool HasReviewPermission
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasReviewPermission");
			return (bool)((ClientObject)this).ObjectData.Properties["HasReviewPermission"];
		}
	}

	[Remote]
	public bool HasViewPermission
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasViewPermission");
			return (bool)((ClientObject)this).ObjectData.Properties["HasViewPermission"];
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
	public bool IsDomainGroup
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsDomainGroup");
			return (bool)((ClientObject)this).ObjectData.Properties["IsDomainGroup"];
		}
	}

	[Remote]
	public bool IsExternalUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsExternalUser");
			return (bool)((ClientObject)this).ObjectData.Properties["IsExternalUser"];
		}
	}

	[Remote]
	public bool IsMemberOfGroup
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsMemberOfGroup");
			return (bool)((ClientObject)this).ObjectData.Properties["IsMemberOfGroup"];
		}
	}

	[Remote]
	public bool IsSiteAdmin
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSiteAdmin");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSiteAdmin"];
		}
	}

	[Remote]
	public string JobTitle
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("JobTitle");
			return (string)((ClientObject)this).ObjectData.Properties["JobTitle"];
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
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
	}

	[Remote]
	public string Picture
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Picture");
			return (string)((ClientObject)this).ObjectData.Properties["Picture"];
		}
	}

	[Remote]
	public Principal Principal
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Principal principal;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Principal", out var value))
			{
				principal = (Principal)value;
			}
			else
			{
				principal = new Principal(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Principal"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Principal"] = principal;
			}
			return principal;
		}
	}

	[Remote]
	public string SipAddress
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SipAddress");
			return (string)((ClientObject)this).ObjectData.Properties["SipAddress"];
		}
	}

	[Remote]
	public User User
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("User", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "User"));
				((ClientObject)this).ObjectData.ClientObjectProperties["User"] = user;
			}
			return user;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ObjectSharingInformationUser(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "CustomRoleNames":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CustomRoleNames"] = reader.ReadString();
			break;
		case "Department":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Department"] = reader.ReadString();
			break;
		case "Email":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Email"] = reader.ReadString();
			break;
		case "HasEditPermission":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasEditPermission"] = reader.ReadBoolean();
			break;
		case "HasReviewPermission":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasReviewPermission"] = reader.ReadBoolean();
			break;
		case "HasViewPermission":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasViewPermission"] = reader.ReadBoolean();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadInt32();
			break;
		case "IsDomainGroup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsDomainGroup"] = reader.ReadBoolean();
			break;
		case "IsExternalUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsExternalUser"] = reader.ReadBoolean();
			break;
		case "IsMemberOfGroup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsMemberOfGroup"] = reader.ReadBoolean();
			break;
		case "IsSiteAdmin":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSiteAdmin"] = reader.ReadBoolean();
			break;
		case "JobTitle":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["JobTitle"] = reader.ReadString();
			break;
		case "LoginName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LoginName"] = reader.ReadString();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "Picture":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Picture"] = reader.ReadString();
			break;
		case "Principal":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Principal", (object)Principal, reader);
			((ClientObject)Principal).FromJson(reader);
			break;
		case "SipAddress":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SipAddress"] = reader.ReadString();
			break;
		case "User":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("User", (object)User, reader);
			((ClientObject)User).FromJson(reader);
			break;
		}
		return flag;
	}
}
