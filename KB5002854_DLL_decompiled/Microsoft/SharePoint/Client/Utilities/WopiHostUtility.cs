using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.WopiHostUtility", ServerTypeId = "{d695593a-d289-4151-9c0f-5aa5c350e98a}")]
public static class WopiHostUtility
{
	[Remote]
	public static IList<WopiWebAppProperties> GetWebApplicationUrls(ClientRuntimeContext context, string appNames, string actions)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{d695593a-d289-4151-9c0f-5aa5c350e98a}", "GetWebApplicationUrls", new object[2] { appNames, actions });
		context.AddQuery(val);
		IList<WopiWebAppProperties> list = new List<WopiWebAppProperties>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<WopiWebAppProperties>(list));
		return list;
	}

	[Remote]
	public static WopiProperties GetWopiTargetPropertiesByUrl(ClientRuntimeContext context, string fileUrl, SPWOPIFrameAction requestedAction)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new WopiProperties(context, (ObjectPath)new ObjectPathStaticMethod(context, "{d695593a-d289-4151-9c0f-5aa5c350e98a}", "GetWopiTargetPropertiesByUrl", new object[2] { fileUrl, requestedAction }));
	}

	[Remote]
	public static FileHandlerWopiProperties GetFileHandlerWopiTargetPropertiesByUrl(ClientRuntimeContext context, string fileUrl, string appId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new FileHandlerWopiProperties(context, (ObjectPath)new ObjectPathStaticMethod(context, "{d695593a-d289-4151-9c0f-5aa5c350e98a}", "GetFileHandlerWopiTargetPropertiesByUrl", new object[2] { fileUrl, appId }));
	}
}
