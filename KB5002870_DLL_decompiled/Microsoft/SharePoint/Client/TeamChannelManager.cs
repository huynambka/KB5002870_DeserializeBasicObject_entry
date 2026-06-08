using System;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.TeamChannelManager", ServerTypeId = "{9c3b73df-2147-4e44-aff6-daf69b75ef2b}")]
public static class TeamChannelManager
{
	[Remote]
	public static Folder AddTeamChannel(ClientRuntimeContext context, ResourcePath parentFolderPath, ResourcePath newFolderPath, string teamChannelUrl)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (parentFolderPath == null)
			{
				throw ClientUtility.CreateArgumentNullException("parentFolderPath");
			}
			if (newFolderPath == null)
			{
				throw ClientUtility.CreateArgumentNullException("newFolderPath");
			}
		}
		return new Folder(context, (ObjectPath)new ObjectPathStaticMethod(context, "{9c3b73df-2147-4e44-aff6-daf69b75ef2b}", "AddTeamChannel", new object[3] { parentFolderPath, newFolderPath, teamChannelUrl }));
	}

	[Remote]
	public static ClientResult<bool> PromoteToTeamChannelById(ClientRuntimeContext context, Guid folderId, string teamChannelUrl, string channelName)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{9c3b73df-2147-4e44-aff6-daf69b75ef2b}", "PromoteToTeamChannelById", new object[3] { folderId, teamChannelUrl, channelName });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<bool> PromoteToTeamChannelByPath(ClientRuntimeContext context, ResourcePath folderPath, string teamChannelUrl, string channelName)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient && folderPath == null)
		{
			throw ClientUtility.CreateArgumentNullException("folderPath");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{9c3b73df-2147-4e44-aff6-daf69b75ef2b}", "PromoteToTeamChannelByPath", new object[3] { folderPath, teamChannelUrl, channelName });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<bool> DemoteTeamChannelByPath(ClientRuntimeContext context, ResourcePath folderPath)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient && folderPath == null)
		{
			throw ClientUtility.CreateArgumentNullException("folderPath");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{9c3b73df-2147-4e44-aff6-daf69b75ef2b}", "DemoteTeamChannelByPath", new object[1] { folderPath });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<bool> DemoteTeamChannelById(ClientRuntimeContext context, Guid folderId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{9c3b73df-2147-4e44-aff6-daf69b75ef2b}", "DemoteTeamChannelById", new object[1] { folderId });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
