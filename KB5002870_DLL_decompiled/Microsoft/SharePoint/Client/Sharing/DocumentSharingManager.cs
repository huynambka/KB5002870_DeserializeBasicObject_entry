using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client.Sharing;

[ScriptType("SP.Sharing.DocumentSharingManager", ServerTypeId = "{10c23c0e-cead-4f15-9deb-a0f1d7507495}")]
public static class DocumentSharingManager
{
	[Remote]
	public static RoleDefinition GetRoleDefinition(ClientRuntimeContext context, Role role)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new RoleDefinition(context, (ObjectPath)new ObjectPathStaticMethod(context, "{10c23c0e-cead-4f15-9deb-a0f1d7507495}", "GetRoleDefinition", new object[1] { role }));
	}

	[Remote]
	public static ClientResult<bool> IsDocumentSharingEnabled(ClientRuntimeContext context, List list)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{10c23c0e-cead-4f15-9deb-a0f1d7507495}", "IsDocumentSharingEnabled", new object[1] { list });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<bool> CanMemberShare(ClientRuntimeContext context, List list)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{10c23c0e-cead-4f15-9deb-a0f1d7507495}", "CanMemberShare", new object[1] { list });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static IList<UserSharingResult> UpdateDocumentSharingInfo(ClientRuntimeContext context, string resourceAddress, IList<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, bool additiveMode, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool propagateAcl)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{10c23c0e-cead-4f15-9deb-a0f1d7507495}", "UpdateDocumentSharingInfo", new object[8] { resourceAddress, userRoleAssignments, validateExistingPermissions, additiveMode, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, propagateAcl });
		context.AddQuery(val);
		IList<UserSharingResult> list = new List<UserSharingResult>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<UserSharingResult>(list));
		return list;
	}

	[Remote]
	public static IEnumerable<SharedWithMeViewItemRemovalResult> RemoveItemsFromSharedWithMeView(ClientRuntimeContext context, IList<string> itemUrls)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{10c23c0e-cead-4f15-9deb-a0f1d7507495}", "RemoveItemsFromSharedWithMeView", new object[1] { itemUrls });
		context.AddQuery(val);
		IEnumerable<SharedWithMeViewItemRemovalResult> enumerable = new List<SharedWithMeViewItemRemovalResult>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<SharedWithMeViewItemRemovalResult>((IList<SharedWithMeViewItemRemovalResult>)enumerable));
		return enumerable;
	}

	[Remote]
	public static IEnumerable<SharedWithMeViewItemRemovalResult> RemoveItemsFromSharedWithMeViewByPath(ClientRuntimeContext context, IList<ResourcePath> itemPaths)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{10c23c0e-cead-4f15-9deb-a0f1d7507495}", "RemoveItemsFromSharedWithMeViewByPath", new object[1] { itemPaths });
		context.AddQuery(val);
		IEnumerable<SharedWithMeViewItemRemovalResult> enumerable = new List<SharedWithMeViewItemRemovalResult>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<SharedWithMeViewItemRemovalResult>((IList<SharedWithMeViewItemRemovalResult>)enumerable));
		return enumerable;
	}
}
