using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.MountPoint", ServerTypeId = "{0489cfad-ccd4-422d-9014-be0f150e4389}")]
public static class MountPoint
{
	[Remote]
	public static void CreateMountPoint(ClientRuntimeContext context, Folder folder, string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{0489cfad-ccd4-422d-9014-be0f150e4389}", "CreateMountPoint", new object[5] { folder, name, targetSiteId, targetWebId, targetUniqueId });
		context.AddQuery(val);
	}

	[Remote]
	public static MountedFolderInfo GetMountedFolderInfo(ClientRuntimeContext context, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new MountedFolderInfo(context, (ObjectPath)new ObjectPathStaticMethod(context, "{0489cfad-ccd4-422d-9014-be0f150e4389}", "GetMountedFolderInfo", new object[3] { targetSiteId, targetWebId, targetUniqueId }));
	}

	[Remote]
	public static IEnumerable<string> GetMountedFolderUrls(ClientRuntimeContext context, List list)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{0489cfad-ccd4-422d-9014-be0f150e4389}", "GetMountedFolderUrls", new object[1] { list });
		context.AddQuery(val);
		IEnumerable<string> enumerable = new List<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<string>((IList<string>)enumerable));
		return enumerable;
	}
}
