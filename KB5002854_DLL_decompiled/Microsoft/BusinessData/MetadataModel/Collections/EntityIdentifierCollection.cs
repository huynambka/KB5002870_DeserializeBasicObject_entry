using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel.Collections;

[ScriptType("SP.BusinessData.Collections.EntityIdentifierCollection", ServerTypeId = "{0bf0d5b7-df64-4520-a1e1-76bc7517ee24}")]
public sealed class EntityIdentifierCollection : ClientObjectCollection<EntityIdentifier>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public EntityIdentifierCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
