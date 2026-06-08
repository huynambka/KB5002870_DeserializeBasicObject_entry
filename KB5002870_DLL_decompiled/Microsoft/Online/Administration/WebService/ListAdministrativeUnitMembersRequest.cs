using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListAdministrativeUnitMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListAdministrativeUnitMembersRequest : Request
{
	private AdministrativeUnitMemberSearchDefinition AdministrativeUnitMemberSearchDefinitionField;

	[DataMember]
	public AdministrativeUnitMemberSearchDefinition AdministrativeUnitMemberSearchDefinition
	{
		get
		{
			return AdministrativeUnitMemberSearchDefinitionField;
		}
		set
		{
			AdministrativeUnitMemberSearchDefinitionField = value;
		}
	}
}
