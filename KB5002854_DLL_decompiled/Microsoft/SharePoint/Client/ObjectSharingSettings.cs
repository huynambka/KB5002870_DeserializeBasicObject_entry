using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client.Sharing;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ObjectSharingSettings", ServerTypeId = "{9ca08afe-29fa-4faf-86af-5bcb06e41969}")]
public class ObjectSharingSettings : ClientObject
{
	[Remote]
	public bool AccessRequestMode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AccessRequestMode");
			return (bool)((ClientObject)this).ObjectData.Properties["AccessRequestMode"];
		}
	}

	[Remote]
	public bool BlockPeoplePickerAndSharing
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BlockPeoplePickerAndSharing");
			return (bool)((ClientObject)this).ObjectData.Properties["BlockPeoplePickerAndSharing"];
		}
	}

	[Remote]
	public bool CanCurrentUserManageOrganizationReadonlyLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserManageOrganizationReadonlyLink");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserManageOrganizationReadonlyLink"];
		}
	}

	[Remote]
	public bool CanCurrentUserManageOrganizationReadWriteLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserManageOrganizationReadWriteLink");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserManageOrganizationReadWriteLink"];
		}
	}

	[Remote]
	public bool CanCurrentUserManageReadonlyLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserManageReadonlyLink");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserManageReadonlyLink"];
		}
	}

	[Remote]
	public bool CanCurrentUserManageReadWriteLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserManageReadWriteLink");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserManageReadWriteLink"];
		}
	}

	[Remote]
	public bool CanCurrentUserRetrieveOrganizationReadonlyLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserRetrieveOrganizationReadonlyLink");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserRetrieveOrganizationReadonlyLink"];
		}
	}

	[Remote]
	public bool CanCurrentUserRetrieveOrganizationReadWriteLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserRetrieveOrganizationReadWriteLink");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserRetrieveOrganizationReadWriteLink"];
		}
	}

	[Remote]
	public bool CanCurrentUserRetrieveReadonlyLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserRetrieveReadonlyLink");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserRetrieveReadonlyLink"];
		}
	}

	[Remote]
	public bool CanCurrentUserRetrieveReadWriteLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserRetrieveReadWriteLink");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserRetrieveReadWriteLink"];
		}
	}

	[Remote]
	public bool CanCurrentUserShareExternally
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserShareExternally");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserShareExternally"];
		}
	}

	[Remote]
	public bool CanCurrentUserShareInternally
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanCurrentUserShareInternally");
			return (bool)((ClientObject)this).ObjectData.Properties["CanCurrentUserShareInternally"];
		}
	}

	[Remote]
	public bool CanSendEmail
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanSendEmail");
			return (bool)((ClientObject)this).ObjectData.Properties["CanSendEmail"];
		}
	}

	[Remote]
	public bool CanSendLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanSendLink");
			return (bool)((ClientObject)this).ObjectData.Properties["CanSendLink"];
		}
	}

	[Remote]
	public bool CanShareFolder
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanShareFolder");
			return (bool)((ClientObject)this).ObjectData.Properties["CanShareFolder"];
		}
	}

	[Remote]
	public Role DefaultShareLinkPermission
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultShareLinkPermission");
			return (Role)((ClientObject)this).ObjectData.Properties["DefaultShareLinkPermission"];
		}
	}

	[Remote]
	public SharingLinkKind DefaultShareLinkType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultShareLinkType");
			return (SharingLinkKind)((ClientObject)this).ObjectData.Properties["DefaultShareLinkType"];
		}
	}

	[Remote]
	public IDictionary<string, string> GroupsList
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GroupsList");
			return (IDictionary<string, string>)((ClientObject)this).ObjectData.Properties["GroupsList"];
		}
	}

	[Remote]
	public bool HasEditRole
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasEditRole");
			return (bool)((ClientObject)this).ObjectData.Properties["HasEditRole"];
		}
	}

	[Remote]
	public bool HasReadRole
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasReadRole");
			return (bool)((ClientObject)this).ObjectData.Properties["HasReadRole"];
		}
	}

	[Remote]
	public string InheritingWebLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("InheritingWebLink");
			return (string)((ClientObject)this).ObjectData.Properties["InheritingWebLink"];
		}
	}

	[Remote]
	public bool IsGuestUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsGuestUser");
			return (bool)((ClientObject)this).ObjectData.Properties["IsGuestUser"];
		}
	}

	[Remote]
	public bool IsPictureLibrary
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsPictureLibrary");
			return (bool)((ClientObject)this).ObjectData.Properties["IsPictureLibrary"];
		}
	}

	[Remote]
	public bool IsUserSiteAdmin
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsUserSiteAdmin");
			return (bool)((ClientObject)this).ObjectData.Properties["IsUserSiteAdmin"];
		}
	}

	[Remote]
	public string ItemId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ItemId");
			return (string)((ClientObject)this).ObjectData.Properties["ItemId"];
		}
	}

	[Remote]
	public string ItemName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ItemName");
			return (string)((ClientObject)this).ObjectData.Properties["ItemName"];
		}
	}

	[Remote]
	public string ItemUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ItemUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ItemUrl"];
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
	public ObjectSharingInformation ObjectSharingInformation
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ObjectSharingInformation objectSharingInformation;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ObjectSharingInformation", out var value))
			{
				objectSharingInformation = (ObjectSharingInformation)value;
			}
			else
			{
				objectSharingInformation = new ObjectSharingInformation(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ObjectSharingInformation"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ObjectSharingInformation"] = objectSharingInformation;
			}
			return objectSharingInformation;
		}
	}

	[Remote]
	public bool PermissionsOnlyMode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PermissionsOnlyMode");
			return (bool)((ClientObject)this).ObjectData.Properties["PermissionsOnlyMode"];
		}
	}

	[Remote]
	public int RequiredAnonymousLinkExpirationInDays
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequiredAnonymousLinkExpirationInDays");
			return (int)((ClientObject)this).ObjectData.Properties["RequiredAnonymousLinkExpirationInDays"];
		}
	}

	[Remote]
	public IDictionary<string, string> Roles
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Roles");
			return (IDictionary<string, string>)((ClientObject)this).ObjectData.Properties["Roles"];
		}
	}

	[Remote]
	public bool ShareByEmailEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShareByEmailEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ShareByEmailEnabled"];
		}
	}

	[Remote]
	public SharePointSharingSettings SharePointSettings
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			SharePointSharingSettings sharePointSharingSettings;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SharePointSettings", out var value))
			{
				sharePointSharingSettings = (SharePointSharingSettings)value;
			}
			else
			{
				sharePointSharingSettings = new SharePointSharingSettings(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SharePointSettings"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SharePointSettings"] = sharePointSharingSettings;
			}
			return sharePointSharingSettings;
		}
	}

	[Remote]
	public SharingPermissionInformationCollection SharingPermissions
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			SharingPermissionInformationCollection sharingPermissionInformationCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SharingPermissions", out var value))
			{
				sharingPermissionInformationCollection = (SharingPermissionInformationCollection)value;
			}
			else
			{
				sharingPermissionInformationCollection = new SharingPermissionInformationCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SharingPermissions"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SharingPermissions"] = sharingPermissionInformationCollection;
			}
			return sharingPermissionInformationCollection;
		}
	}

	[Remote]
	public bool ShowExternalSharingWarning
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShowExternalSharingWarning");
			return (bool)((ClientObject)this).ObjectData.Properties["ShowExternalSharingWarning"];
		}
	}

	[Remote]
	public IDictionary<string, string> SimplifiedRoles
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SimplifiedRoles");
			return (IDictionary<string, string>)((ClientObject)this).ObjectData.Properties["SimplifiedRoles"];
		}
	}

	[Remote]
	public bool SupportsAclPropagation
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SupportsAclPropagation");
			return (bool)((ClientObject)this).ObjectData.Properties["SupportsAclPropagation"];
		}
	}

	[Remote]
	public string WebUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebUrl");
			return (string)((ClientObject)this).ObjectData.Properties["WebUrl"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ObjectSharingSettings(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AccessRequestMode":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AccessRequestMode"] = reader.ReadBoolean();
			break;
		case "BlockPeoplePickerAndSharing":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BlockPeoplePickerAndSharing"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserManageOrganizationReadonlyLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserManageOrganizationReadonlyLink"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserManageOrganizationReadWriteLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserManageOrganizationReadWriteLink"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserManageReadonlyLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserManageReadonlyLink"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserManageReadWriteLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserManageReadWriteLink"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserRetrieveOrganizationReadonlyLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserRetrieveOrganizationReadonlyLink"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserRetrieveOrganizationReadWriteLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserRetrieveOrganizationReadWriteLink"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserRetrieveReadonlyLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserRetrieveReadonlyLink"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserRetrieveReadWriteLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserRetrieveReadWriteLink"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserShareExternally":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserShareExternally"] = reader.ReadBoolean();
			break;
		case "CanCurrentUserShareInternally":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanCurrentUserShareInternally"] = reader.ReadBoolean();
			break;
		case "CanSendEmail":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanSendEmail"] = reader.ReadBoolean();
			break;
		case "CanSendLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanSendLink"] = reader.ReadBoolean();
			break;
		case "CanShareFolder":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanShareFolder"] = reader.ReadBoolean();
			break;
		case "DefaultShareLinkPermission":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultShareLinkPermission"] = reader.ReadEnum<Role>();
			break;
		case "DefaultShareLinkType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultShareLinkType"] = reader.ReadEnum<SharingLinkKind>();
			break;
		case "GroupsList":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GroupsList"] = reader.ReadDictionary<string>();
			break;
		case "HasEditRole":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasEditRole"] = reader.ReadBoolean();
			break;
		case "HasReadRole":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasReadRole"] = reader.ReadBoolean();
			break;
		case "InheritingWebLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["InheritingWebLink"] = reader.ReadString();
			break;
		case "IsGuestUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsGuestUser"] = reader.ReadBoolean();
			break;
		case "IsPictureLibrary":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsPictureLibrary"] = reader.ReadBoolean();
			break;
		case "IsUserSiteAdmin":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsUserSiteAdmin"] = reader.ReadBoolean();
			break;
		case "ItemId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemId"] = reader.ReadString();
			break;
		case "ItemName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemName"] = reader.ReadString();
			break;
		case "ItemUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemUrl"] = reader.ReadString();
			break;
		case "ListId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListId"] = reader.ReadGuid();
			break;
		case "ObjectSharingInformation":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ObjectSharingInformation", (object)ObjectSharingInformation, reader);
			((ClientObject)ObjectSharingInformation).FromJson(reader);
			break;
		case "PermissionsOnlyMode":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PermissionsOnlyMode"] = reader.ReadBoolean();
			break;
		case "RequiredAnonymousLinkExpirationInDays":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequiredAnonymousLinkExpirationInDays"] = reader.ReadInt32();
			break;
		case "Roles":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Roles"] = reader.ReadDictionary<string>();
			break;
		case "ShareByEmailEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShareByEmailEnabled"] = reader.ReadBoolean();
			break;
		case "SharePointSettings":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SharePointSettings", (object)SharePointSettings, reader);
			((ClientObject)SharePointSettings).FromJson(reader);
			break;
		case "SharingPermissions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SharingPermissions", (object)SharingPermissions, reader);
			((ClientObject)SharingPermissions).FromJson(reader);
			break;
		case "ShowExternalSharingWarning":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShowExternalSharingWarning"] = reader.ReadBoolean();
			break;
		case "SimplifiedRoles":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SimplifiedRoles"] = reader.ReadDictionary<string>();
			break;
		case "SupportsAclPropagation":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SupportsAclPropagation"] = reader.ReadBoolean();
			break;
		case "WebUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebUrl"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
