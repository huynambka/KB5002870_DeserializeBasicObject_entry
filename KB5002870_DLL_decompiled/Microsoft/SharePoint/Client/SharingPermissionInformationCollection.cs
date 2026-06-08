using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SharingPermissionInformationCollection", ServerTypeId = "{7ee2a862-17c8-46b8-8f66-0373ee06afbf}")]
public class SharingPermissionInformationCollection : ClientObjectCollection<SharingPermissionInformation>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SharingPermissionInformationCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
