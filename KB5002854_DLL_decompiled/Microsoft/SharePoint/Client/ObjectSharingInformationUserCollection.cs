using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ObjectSharingInformationUserCollection", ServerTypeId = "{1eca4555-5715-4122-9c3d-0ab651518bc1}")]
public class ObjectSharingInformationUserCollection : ClientObjectCollection<ObjectSharingInformationUser>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ObjectSharingInformationUserCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
