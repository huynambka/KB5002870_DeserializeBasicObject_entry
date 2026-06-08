using System.ComponentModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel.Collections;

[ScriptType("SP.BusinessData.Collections.EntityInstanceCollection", ServerTypeId = "{973b9891-3bef-4117-9e6f-90bdd6746d03}")]
public sealed class EntityInstanceCollection : ClientObjectCollection<EntityInstance>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public EntityInstanceCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
