using System.ComponentModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel;

[ScriptType("SP.BusinessData.ReturnParameterCollection", ServerTypeId = "{48264c2b-6775-458b-88de-0c2a11938a03}")]
public class ReturnParameterCollection : ClientObjectCollection<EntityFieldValueDictionary>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ReturnParameterCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
