using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppTileProperties", ServerTypeId = "{9e132b04-191d-415f-9eee-87becc7cc9a0}")]
public static class AppTileProperties
{
	[Remote]
	public static ClientResult<AppProperties> GetAppProperties(ClientRuntimeContext context, Guid appId, AppType appType, Guid productId, AppSource appSource, string assetId, string contentMarket, bool isTenantApp)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{9e132b04-191d-415f-9eee-87becc7cc9a0}", "GetAppProperties", new object[7] { appId, appType, productId, appSource, assetId, contentMarket, isTenantApp });
		context.AddQuery(val);
		ClientResult<AppProperties> val2 = new ClientResult<AppProperties>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
