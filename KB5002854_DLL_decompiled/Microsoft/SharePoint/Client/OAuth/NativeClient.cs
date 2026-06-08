using System.ComponentModel;

namespace Microsoft.SharePoint.Client.OAuth;

[ScriptType("SP.OAuth.NativeClient", ServerTypeId = "{5b5b3a87-6976-4485-96a7-55a324af6ce0}")]
public class NativeClient : ClientObject
{
	public NativeClient(ClientRuntimeContext context)
		: this(context, (ObjectPath)new ObjectPathConstructor(context, "{5b5b3a87-6976-4485-96a7-55a324af6ce0}", (object[])null))
	{
	}//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	//IL_0013: Expected O, but got Unknown


	[EditorBrowsable(EditorBrowsableState.Never)]
	public NativeClient(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public void Authenticate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Authenticate", (object[])null);
		context.AddQuery(val);
	}
}
