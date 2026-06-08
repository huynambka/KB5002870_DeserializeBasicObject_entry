using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SharingUserCollection", ServerTypeId = "{eadf1a24-3786-44dd-8c4f-1b16e787f4ad}")]
public class SharingUserCollection : ClientObjectCollection<User>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SharingUserCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
