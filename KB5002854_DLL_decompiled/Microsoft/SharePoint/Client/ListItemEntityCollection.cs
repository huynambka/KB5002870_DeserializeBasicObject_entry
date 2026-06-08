using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListItemEntityCollection", ServerTypeId = "{ff83e272-f05f-4215-93e2-2c6df20ec8c7}")]
public class ListItemEntityCollection : ClientObjectCollection<ListItem>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ListItemEntityCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
