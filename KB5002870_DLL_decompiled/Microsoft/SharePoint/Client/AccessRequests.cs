using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AccessRequests", ServerTypeId = "{e7dae9f6-8aa5-4b86-92c8-61941d774c44}")]
public static class AccessRequests
{
	[Remote]
	public static void ChangeRequestStatus(ClientRuntimeContext context, int itemId, int newStatus, string convStr, string permType, int permissionLevel)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{e7dae9f6-8aa5-4b86-92c8-61941d774c44}", "ChangeRequestStatus", new object[5] { itemId, newStatus, convStr, permType, permissionLevel });
		context.AddQuery(val);
	}

	[Remote]
	public static void ChangeRequestStatusBulk(ClientRuntimeContext context, IList<int> requestIds, int newStatus)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{e7dae9f6-8aa5-4b86-92c8-61941d774c44}", "ChangeRequestStatusBulk", new object[2] { requestIds, newStatus });
		context.AddQuery(val);
	}

	[Remote]
	public static void UpdateConversation(ClientRuntimeContext context, int itemId, string convStr, Web web)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{e7dae9f6-8aa5-4b86-92c8-61941d774c44}", "UpdateConversation", new object[3] { itemId, convStr, web });
		context.AddQuery(val);
	}
}
