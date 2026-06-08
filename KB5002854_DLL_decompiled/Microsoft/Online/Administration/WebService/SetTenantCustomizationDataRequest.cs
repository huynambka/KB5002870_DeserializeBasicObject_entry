using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetTenantCustomizationDataRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetTenantCustomizationDataRequest : Request
{
	private TenantCustomizationData PropertiesField;

	[DataMember]
	public TenantCustomizationData Properties
	{
		get
		{
			return PropertiesField;
		}
		set
		{
			PropertiesField = value;
		}
	}
}
