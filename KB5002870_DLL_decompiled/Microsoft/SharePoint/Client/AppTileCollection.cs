using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppTileCollection", ServerTypeId = "{8dd21099-80db-4719-b12a-555456f8930c}")]
public sealed class AppTileCollection : ClientObjectCollection<AppTile>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppTileCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
