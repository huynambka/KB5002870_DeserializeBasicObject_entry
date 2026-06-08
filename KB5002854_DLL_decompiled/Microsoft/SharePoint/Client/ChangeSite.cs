using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeSite", ServerTypeId = "{81aff0de-302e-4d01-91d5-96192f77bc29}")]
public sealed class ChangeSite : Change
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ChangeSite(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
