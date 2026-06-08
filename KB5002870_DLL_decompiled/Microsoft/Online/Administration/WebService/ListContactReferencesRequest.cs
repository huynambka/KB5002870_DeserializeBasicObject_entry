using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListContactReferencesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListContactReferencesRequest : Request
{
	private ReferenceSearchDefinition ContactReferenceSearchDefinitionField;

	[DataMember]
	public ReferenceSearchDefinition ContactReferenceSearchDefinition
	{
		get
		{
			return ContactReferenceSearchDefinitionField;
		}
		set
		{
			ContactReferenceSearchDefinitionField = value;
		}
	}
}
