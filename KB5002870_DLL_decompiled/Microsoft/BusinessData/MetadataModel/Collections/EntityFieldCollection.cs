using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel.Collections;

[ScriptType("SP.BusinessData.Collections.EntityFieldCollection", ServerTypeId = "{53746712-30f8-4626-8bc5-b1a421452652}")]
public sealed class EntityFieldCollection : ClientObjectCollection<EntityField>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public EntityFieldCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
