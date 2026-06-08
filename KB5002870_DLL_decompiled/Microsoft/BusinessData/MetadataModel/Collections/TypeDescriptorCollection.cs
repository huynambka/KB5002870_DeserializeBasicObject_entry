using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel.Collections;

[ScriptType("SP.BusinessData.Collections.TypeDescriptorCollection", ServerTypeId = "{e33cca95-e780-4a9e-8704-fee069a29e02}")]
public sealed class TypeDescriptorCollection : ClientObjectCollection<TypeDescriptor>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public TypeDescriptorCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
