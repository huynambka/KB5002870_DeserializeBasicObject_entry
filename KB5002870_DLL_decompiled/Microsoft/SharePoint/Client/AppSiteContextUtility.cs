using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppSiteContextUtility", ServerTypeId = "{d6cbdc41-0a1e-4711-bb3b-69d81746a39b}")]
public static class AppSiteContextUtility
{
	[Remote]
	public static IList<AppSiteContext> GetAppSiteContextCollection(ClientRuntimeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{d6cbdc41-0a1e-4711-bb3b-69d81746a39b}", "GetAppSiteContextCollection", (object[])null);
		context.AddQuery(val);
		IList<AppSiteContext> list = new List<AppSiteContext>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<AppSiteContext>(list));
		return list;
	}
}
