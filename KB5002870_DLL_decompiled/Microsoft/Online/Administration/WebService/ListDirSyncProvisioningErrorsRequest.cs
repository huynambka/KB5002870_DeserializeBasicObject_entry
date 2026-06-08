using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListDirSyncProvisioningErrorsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListDirSyncProvisioningErrorsRequest : Request
{
	private DirSyncProvisioningErrorSearchDefinition DirSyncProvisioningErrorSearchDefinitionField;

	[DataMember]
	public DirSyncProvisioningErrorSearchDefinition DirSyncProvisioningErrorSearchDefinition
	{
		get
		{
			return DirSyncProvisioningErrorSearchDefinitionField;
		}
		set
		{
			DirSyncProvisioningErrorSearchDefinitionField = value;
		}
	}
}
