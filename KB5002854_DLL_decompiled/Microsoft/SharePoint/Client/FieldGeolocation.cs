using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldGeolocation", ServerTypeId = "{d5a367f2-3b74-4984-ab50-9a700883c90b}")]
public class FieldGeolocation : Field
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldGeolocation(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
