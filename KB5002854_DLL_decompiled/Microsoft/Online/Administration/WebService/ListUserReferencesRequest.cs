using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListUserReferencesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListUserReferencesRequest : Request
{
	private ReferenceSearchDefinition UserReferenceSearchDefinitionField;

	[DataMember]
	public ReferenceSearchDefinition UserReferenceSearchDefinition
	{
		get
		{
			return UserReferenceSearchDefinitionField;
		}
		set
		{
			UserReferenceSearchDefinitionField = value;
		}
	}
}
