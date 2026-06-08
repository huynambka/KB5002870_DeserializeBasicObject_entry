using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ObjectSharingInformation", ServerTypeId = "{e7dae9f6-8ca5-4286-92c8-61941d774c44}")]
public class ObjectSharingInformation : ClientObject
{
	[Remote]
	public string AnonymousEditLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AnonymousEditLink");
			return (string)((ClientObject)this).ObjectData.Properties["AnonymousEditLink"];
		}
	}

	[Remote]
	public string AnonymousViewLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AnonymousViewLink");
			return (string)((ClientObject)this).ObjectData.Properties["AnonymousViewLink"];
		}
	}

	[Remote]
	public bool CanBeShared
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanBeShared");
			return (bool)((ClientObject)this).ObjectData.Properties["CanBeShared"];
		}
	}

	[Remote]
	public bool CanBeUnshared
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanBeUnshared");
			return (bool)((ClientObject)this).ObjectData.Properties["CanBeUnshared"];
		}
	}

	[Remote]
	public bool CanManagePermissions
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanManagePermissions");
			return (bool)((ClientObject)this).ObjectData.Properties["CanManagePermissions"];
		}
	}

	[Remote]
	public bool HasPendingAccessRequests
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasPendingAccessRequests");
			return (bool)((ClientObject)this).ObjectData.Properties["HasPendingAccessRequests"];
		}
	}

	[Remote]
	public bool HasPermissionLevels
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasPermissionLevels");
			return (bool)((ClientObject)this).ObjectData.Properties["HasPermissionLevels"];
		}
	}

	[Remote]
	public bool IsFolder
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsFolder");
			return (bool)((ClientObject)this).ObjectData.Properties["IsFolder"];
		}
	}

	[Remote]
	public bool IsSharedWithCurrentUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSharedWithCurrentUser");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSharedWithCurrentUser"];
		}
	}

	[Remote]
	public bool IsSharedWithGuest
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSharedWithGuest");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSharedWithGuest"];
		}
	}

	[Remote]
	public bool IsSharedWithMany
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSharedWithMany");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSharedWithMany"];
		}
	}

	[Remote]
	public bool IsSharedWithSecurityGroup
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSharedWithSecurityGroup");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSharedWithSecurityGroup"];
		}
	}

	[Remote]
	public string PendingAccessRequestsLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PendingAccessRequestsLink");
			return (string)((ClientObject)this).ObjectData.Properties["PendingAccessRequestsLink"];
		}
	}

	[Remote]
	public ObjectSharingInformationUserCollection SharedWithUsersCollection
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ObjectSharingInformationUserCollection objectSharingInformationUserCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SharedWithUsersCollection", out var value))
			{
				objectSharingInformationUserCollection = (ObjectSharingInformationUserCollection)value;
			}
			else
			{
				objectSharingInformationUserCollection = new ObjectSharingInformationUserCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SharedWithUsersCollection"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SharedWithUsersCollection"] = objectSharingInformationUserCollection;
			}
			return objectSharingInformationUserCollection;
		}
	}

	[Remote]
	public IEnumerable<SharingLinkInfo> SharingLinks
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SharingLinks");
			return (IEnumerable<SharingLinkInfo>)((ClientObject)this).ObjectData.Properties["SharingLinks"];
		}
	}

	[Remote]
	public ulong TotalFileCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalFileCount");
			return (ulong)((ClientObject)this).ObjectData.Properties["TotalFileCount"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ObjectSharingInformation(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AnonymousEditLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AnonymousEditLink"] = reader.ReadString();
			break;
		case "AnonymousViewLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AnonymousViewLink"] = reader.ReadString();
			break;
		case "CanBeShared":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanBeShared"] = reader.ReadBoolean();
			break;
		case "CanBeUnshared":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanBeUnshared"] = reader.ReadBoolean();
			break;
		case "CanManagePermissions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanManagePermissions"] = reader.ReadBoolean();
			break;
		case "HasPendingAccessRequests":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasPendingAccessRequests"] = reader.ReadBoolean();
			break;
		case "HasPermissionLevels":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasPermissionLevels"] = reader.ReadBoolean();
			break;
		case "IsFolder":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsFolder"] = reader.ReadBoolean();
			break;
		case "IsSharedWithCurrentUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSharedWithCurrentUser"] = reader.ReadBoolean();
			break;
		case "IsSharedWithGuest":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSharedWithGuest"] = reader.ReadBoolean();
			break;
		case "IsSharedWithMany":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSharedWithMany"] = reader.ReadBoolean();
			break;
		case "IsSharedWithSecurityGroup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSharedWithSecurityGroup"] = reader.ReadBoolean();
			break;
		case "PendingAccessRequestsLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PendingAccessRequestsLink"] = reader.ReadString();
			break;
		case "SharedWithUsersCollection":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SharedWithUsersCollection", (object)SharedWithUsersCollection, reader);
			((ClientObject)SharedWithUsersCollection).FromJson(reader);
			break;
		case "SharingLinks":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SharingLinks"] = reader.ReadList<SharingLinkInfo>();
			break;
		case "TotalFileCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalFileCount"] = reader.ReadUInt64();
			break;
		}
		return flag;
	}

	[Remote]
	public ClientObjectList<ObjectSharingInformationUser> GetSharedWithUsers()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ClientObjectList<ObjectSharingInformationUser>(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetSharedWithUsers", (object[])null));
	}

	[Remote]
	public static ObjectSharingInformation GetListItemSharingInformation(ClientRuntimeContext context, Guid listID, int itemID, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ObjectSharingInformation(context, (ObjectPath)new ObjectPathStaticMethod(context, "{e7dae9f6-8ca5-4286-92c8-61941d774c44}", "GetListItemSharingInformation", new object[8] { listID, itemID, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests }));
	}

	[Remote]
	public static ObjectSharingInformation GetWebSharingInformation(ClientRuntimeContext context, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ObjectSharingInformation(context, (ObjectPath)new ObjectPathStaticMethod(context, "{e7dae9f6-8ca5-4286-92c8-61941d774c44}", "GetWebSharingInformation", new object[6] { excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests }));
	}

	[Remote]
	public static ObjectSharingInformation GetObjectSharingInformation(ClientRuntimeContext context, SecurableObject securableObject, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ObjectSharingInformation(context, (ObjectPath)new ObjectPathStaticMethod(context, "{e7dae9f6-8ca5-4286-92c8-61941d774c44}", "GetObjectSharingInformation", new object[8] { securableObject, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels }));
	}

	[Remote]
	public static ObjectSharingInformation GetObjectSharingInformationByUrl(ClientRuntimeContext context, string objectUrl, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ObjectSharingInformation(context, (ObjectPath)new ObjectPathStaticMethod(context, "{e7dae9f6-8ca5-4286-92c8-61941d774c44}", "GetObjectSharingInformationByUrl", new object[8] { objectUrl, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels }));
	}

	[Remote]
	public static ObjectSharingInformation GetObjectSharingInformation2(ClientRuntimeContext context, SecurableObject securableObject, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels, bool forceRetrievePermissionLevels)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ObjectSharingInformation(context, (ObjectPath)new ObjectPathStaticMethod(context, "{e7dae9f6-8ca5-4286-92c8-61941d774c44}", "GetObjectSharingInformation2", new object[9] { securableObject, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels, forceRetrievePermissionLevels }));
	}

	[Remote]
	public static ClientResult<UserSharingCapabilities> CanCurrentUserShare(ClientRuntimeContext context, string docId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{e7dae9f6-8ca5-4286-92c8-61941d774c44}", "CanCurrentUserShare", new object[1] { docId });
		context.AddQuery(val);
		ClientResult<UserSharingCapabilities> val2 = new ClientResult<UserSharingCapabilities>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<UserSharingCapabilities> CanCurrentUserShareRemote(ClientRuntimeContext context, string docId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{e7dae9f6-8ca5-4286-92c8-61941d774c44}", "CanCurrentUserShareRemote", new object[1] { docId });
		context.AddQuery(val);
		ClientResult<UserSharingCapabilities> val2 = new ClientResult<UserSharingCapabilities>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
