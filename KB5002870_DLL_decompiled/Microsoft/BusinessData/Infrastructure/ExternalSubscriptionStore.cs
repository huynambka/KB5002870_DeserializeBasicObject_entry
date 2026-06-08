using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Infrastructure;

[ScriptType("SP.BusinessData.Infrastructure.ExternalSubscriptionStore", ServerTypeId = "{b5d4dfa9-e948-4068-a32b-012eea5a1a61}")]
public class ExternalSubscriptionStore : ClientObject
{
	public ExternalSubscriptionStore(ClientRuntimeContext context, Web web)
		: this(context, (ObjectPath)new ObjectPathConstructor(context, "{b5d4dfa9-e948-4068-a32b-012eea5a1a61}", new object[1] { web }))
	{
	}//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	//IL_001e: Expected O, but got Unknown


	[EditorBrowsable(EditorBrowsableState.Never)]
	public ExternalSubscriptionStore(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public void IndexStore()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "IndexStore", (object[])null);
		context.AddQuery(val);
	}
}
