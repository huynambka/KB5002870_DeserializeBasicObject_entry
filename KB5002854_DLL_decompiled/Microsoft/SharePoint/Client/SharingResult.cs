using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client.Sharing;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SharingResult", ServerTypeId = "{aeb0dda7-3371-4e99-8063-9aff83bb44e6}")]
public class SharingResult : ClientObject
{
	[Remote]
	public string ErrorMessage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ErrorMessage");
			return (string)((ClientObject)this).ObjectData.Properties["ErrorMessage"];
		}
	}

	[Remote]
	public GroupCollection GroupsSharedWith
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			GroupCollection groupCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("GroupsSharedWith", out var value))
			{
				groupCollection = (GroupCollection)value;
			}
			else
			{
				groupCollection = new GroupCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "GroupsSharedWith"));
				((ClientObject)this).ObjectData.ClientObjectProperties["GroupsSharedWith"] = groupCollection;
			}
			return groupCollection;
		}
	}

	[Remote]
	public Group GroupUsersAddedTo
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Group obj;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("GroupUsersAddedTo", out var value))
			{
				obj = (Group)value;
			}
			else
			{
				obj = new Group(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "GroupUsersAddedTo"));
				((ClientObject)this).ObjectData.ClientObjectProperties["GroupUsersAddedTo"] = obj;
			}
			return obj;
		}
	}

	[Remote]
	public string IconUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IconUrl");
			return (string)((ClientObject)this).ObjectData.Properties["IconUrl"];
		}
	}

	[Remote]
	public IList<SPInvitationCreationResult> InvitedUsers
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("InvitedUsers");
			return (IList<SPInvitationCreationResult>)((ClientObject)this).ObjectData.Properties["InvitedUsers"];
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
	public string PermissionsPageRelativeUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PermissionsPageRelativeUrl");
			return (string)((ClientObject)this).ObjectData.Properties["PermissionsPageRelativeUrl"];
		}
	}

	[Remote]
	public SharingOperationStatusCode StatusCode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StatusCode");
			return (SharingOperationStatusCode)((ClientObject)this).ObjectData.Properties["StatusCode"];
		}
	}

	[Remote]
	public IList<UserSharingResult> UniquelyPermissionedUsers
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UniquelyPermissionedUsers");
			return (IList<UserSharingResult>)((ClientObject)this).ObjectData.Properties["UniquelyPermissionedUsers"];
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
	public IList<UserSharingResult> UsersAddedToGroup
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UsersAddedToGroup");
			return (IList<UserSharingResult>)((ClientObject)this).ObjectData.Properties["UsersAddedToGroup"];
		}
	}

	[Remote]
	public SharingUserCollection UsersWithAccessRequests
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			SharingUserCollection sharingUserCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("UsersWithAccessRequests", out var value))
			{
				sharingUserCollection = (SharingUserCollection)value;
			}
			else
			{
				sharingUserCollection = new SharingUserCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "UsersWithAccessRequests"));
				((ClientObject)this).ObjectData.ClientObjectProperties["UsersWithAccessRequests"] = sharingUserCollection;
			}
			return sharingUserCollection;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SharingResult(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ErrorMessage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ErrorMessage"] = reader.ReadString();
			break;
		case "GroupsSharedWith":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("GroupsSharedWith", (object)GroupsSharedWith, reader);
			((ClientObject)GroupsSharedWith).FromJson(reader);
			break;
		case "GroupUsersAddedTo":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("GroupUsersAddedTo", (object)GroupUsersAddedTo, reader);
			((ClientObject)GroupUsersAddedTo).FromJson(reader);
			break;
		case "IconUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IconUrl"] = reader.ReadString();
			break;
		case "InvitedUsers":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["InvitedUsers"] = reader.ReadList<SPInvitationCreationResult>();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "PermissionsPageRelativeUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PermissionsPageRelativeUrl"] = reader.ReadString();
			break;
		case "StatusCode":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StatusCode"] = reader.ReadEnum<SharingOperationStatusCode>();
			break;
		case "UniquelyPermissionedUsers":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UniquelyPermissionedUsers"] = reader.ReadList<UserSharingResult>();
			break;
		case "Url":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Url"] = reader.ReadString();
			break;
		case "UsersAddedToGroup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UsersAddedToGroup"] = reader.ReadList<UserSharingResult>();
			break;
		case "UsersWithAccessRequests":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("UsersWithAccessRequests", (object)UsersWithAccessRequests, reader);
			((ClientObject)UsersWithAccessRequests).FromJson(reader);
			break;
		}
		return flag;
	}
}
