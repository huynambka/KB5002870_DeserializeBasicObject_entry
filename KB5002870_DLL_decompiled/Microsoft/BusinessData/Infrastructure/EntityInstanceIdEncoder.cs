using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Infrastructure;

[ScriptType("Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder", ServerTypeId = "{7b23e667-073d-42e2-b519-2ff52345735a}")]
public static class EntityInstanceIdEncoder
{
	[Remote]
	public static ClientResult<string> EncodeEntityInstanceId(ClientRuntimeContext context, object[] subIdentifiers)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{7b23e667-073d-42e2-b519-2ff52345735a}", "EncodeEntityInstanceId", new object[1] { subIdentifiers });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
