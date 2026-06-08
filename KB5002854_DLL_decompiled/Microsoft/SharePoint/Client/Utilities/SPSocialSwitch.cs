using System;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.SPSocialSwitch", ServerTypeId = "{aa7f12fa-ffe8-4607-a085-09a563d77eeb}")]
public static class SPSocialSwitch
{
	[Remote]
	public static ClientResult<bool> IsFollowingFeatureEnabled(ClientRuntimeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{aa7f12fa-ffe8-4607-a085-09a563d77eeb}", "IsFollowingFeatureEnabled", (object[])null);
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
