using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldGuid", ServerTypeId = "{768b27aa-a4e0-4cfb-9956-1f7f0e93fb42}")]
public class FieldGuid : Field
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldGuid(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
