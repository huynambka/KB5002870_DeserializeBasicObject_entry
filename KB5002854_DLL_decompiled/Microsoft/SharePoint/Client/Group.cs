using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Group", ServerTypeId = "{e54ad5f1-ce4e-453b-b7f7-aea6556c9c40}")]
public sealed class Group : Principal
{
	[Remote]
	public bool AllowMembersEditMembership
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowMembersEditMembership");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowMembersEditMembership"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowMembersEditMembership"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowMembersEditMembership", (object)value));
			}
		}
	}

	[Remote]
	public bool AllowRequestToJoinLeave
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowRequestToJoinLeave");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowRequestToJoinLeave"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowRequestToJoinLeave"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowRequestToJoinLeave", (object)value));
			}
		}
	}

	[Remote]
	public bool AutoAcceptRequestToJoinLeave
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AutoAcceptRequestToJoinLeave");
			return (bool)((ClientObject)this).ObjectData.Properties["AutoAcceptRequestToJoinLeave"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AutoAcceptRequestToJoinLeave"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AutoAcceptRequestToJoinLeave", (object)value));
			}
		}
	}

	[Remote]
	public bool CanCurrentUserEditMembership
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserEditMembership");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserEditMembership"];
		}
	}

	[Remote]
	public bool CanCurrentUserManageGroup
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserManageGroup");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserManageGroup"];
		}
	}

	[Remote]
	public bool CanCurrentUserViewMembership
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserViewMembership");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserViewMembership"];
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
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Description"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Description", (object)value));
			}
		}
	}

	[Remote]
	public bool OnlyAllowMembersViewMembership
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OnlyAllowMembersViewMembership");
			return (bool)((ClientObject)this).ObjectData.Properties["OnlyAllowMembersViewMembership"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OnlyAllowMembersViewMembership"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OnlyAllowMembersViewMembership", (object)value));
			}
		}
	}

	[Remote]
	public Principal Owner
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Principal principal;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Owner", out var value))
			{
				principal = (Principal)value;
			}
			else
			{
				principal = new Principal(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Owner"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Owner"] = principal;
			}
			return principal;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["Owner"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Owner", (object)value));
			}
		}
	}

	[Remote]
	public string OwnerTitle
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OwnerTitle");
			return (string)((ClientObject)this).ObjectData.Properties["OwnerTitle"];
		}
	}

	[Remote]
	public string RequestToJoinLeaveEmailSetting
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequestToJoinLeaveEmailSetting");
			return (string)((ClientObject)this).ObjectData.Properties["RequestToJoinLeaveEmailSetting"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RequestToJoinLeaveEmailSetting"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RequestToJoinLeaveEmailSetting", (object)value));
			}
		}
	}

	[Remote]
	public UserCollection Users
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			UserCollection userCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Users", out var value))
			{
				userCollection = (UserCollection)value;
			}
			else
			{
				userCollection = new UserCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Users"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Users"] = userCollection;
			}
			return userCollection;
		}
	}

	internal void InitFromCreationInformation(GroupCreationInformation creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["Title"] = creation.Title;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Group(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AllowMembersEditMembership":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowMembersEditMembership"] = reader.ReadBoolean();
			break;
		case "AllowRequestToJoinLeave":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowRequestToJoinLeave"] = reader.ReadBoolean();
			break;
		case "AutoAcceptRequestToJoinLeave":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AutoAcceptRequestToJoinLeave"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserEditMembership":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserEditMembership"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserManageGroup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserManageGroup"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserViewMembership":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserViewMembership"] = reader.ReadBoolean();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "OnlyAllowMembersViewMembership":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OnlyAllowMembersViewMembership"] = reader.ReadBoolean();
			break;
		case "Owner":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Owner", (object)Owner, reader);
			((ClientObject)Owner).FromJson(reader);
			break;
		case "OwnerTitle":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OwnerTitle"] = reader.ReadString();
			break;
		case "RequestToJoinLeaveEmailSetting":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequestToJoinLeaveEmailSetting"] = reader.ReadString();
			break;
		case "Users":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Users", (object)Users, reader);
			((ClientObject)Users).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
	}
}
