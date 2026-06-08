using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CompatibilityRange", ServerTypeId = "{3a64e199-fbe8-4277-960b-9067471cf64b}")]
public class CompatibilityRange : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public CompatibilityRange(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
