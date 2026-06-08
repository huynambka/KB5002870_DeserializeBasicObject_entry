using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ScriptSafeDomain", ServerTypeId = "{87136b0d-6fc3-40f8-9348-1a2d332363c1}")]
public class ScriptSafeDomain : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ScriptSafeDomain(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
	}
}
