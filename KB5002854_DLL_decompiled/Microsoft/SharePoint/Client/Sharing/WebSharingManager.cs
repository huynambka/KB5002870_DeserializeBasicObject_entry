using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client.Sharing;

[ScriptType("SP.Sharing.WebSharingManager", ServerTypeId = "{a187f049-f067-42cd-977b-79e85ea2a9fa}")]
public static class WebSharingManager
{
	[Remote]
	public static ClientResult<bool> CanMemberShare(ClientRuntimeContext context, Web web)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a187f049-f067-42cd-977b-79e85ea2a9fa}", "CanMemberShare", new object[1] { web });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static IList<UserSharingResult> UpdateWebSharingInformation(ClientRuntimeContext context, Web web, IList<UserRoleAssignment> userRoleAssignments, bool sendServerManagedNotification, string customMessage, bool additivePermission, bool allowExternalSharing)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a187f049-f067-42cd-977b-79e85ea2a9fa}", "UpdateWebSharingInformation", new object[6] { web, userRoleAssignments, sendServerManagedNotification, customMessage, additivePermission, allowExternalSharing });
		context.AddQuery(val);
		IList<UserSharingResult> list = new List<UserSharingResult>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<UserSharingResult>(list));
		return list;
	}
}
