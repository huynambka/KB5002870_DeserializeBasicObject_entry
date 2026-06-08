using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListAdministrativeUnitsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListAdministrativeUnitsRequest : Request
{
	private AdministrativeUnitSearchDefinition AdministrativeUnitSearchDefinitionField;

	[DataMember]
	public AdministrativeUnitSearchDefinition AdministrativeUnitSearchDefinition
	{
		get
		{
			return AdministrativeUnitSearchDefinitionField;
		}
		set
		{
			AdministrativeUnitSearchDefinitionField = value;
		}
	}
}
