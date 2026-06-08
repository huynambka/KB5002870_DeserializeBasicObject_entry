using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel.Collections;

[ScriptType("SP.BusinessData.Collections.LobSystemInstanceCollection", ServerTypeId = "{3688d19c-d248-48cd-a46e-5f6719073953}")]
public sealed class LobSystemInstanceCollection : ClientObjectCollection<LobSystemInstance>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public LobSystemInstanceCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
