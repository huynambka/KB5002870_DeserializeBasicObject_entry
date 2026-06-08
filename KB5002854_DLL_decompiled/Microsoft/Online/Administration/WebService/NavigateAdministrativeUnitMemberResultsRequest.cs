using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "NavigateAdministrativeUnitMemberResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class NavigateAdministrativeUnitMemberResultsRequest : Request
{
	private byte[] ListContextField;

	private Page PageToNavigateField;

	[DataMember]
	public byte[] ListContext
	{
		get
		{
			return ListContextField;
		}
		set
		{
			ListContextField = value;
		}
	}

	[DataMember]
	public Page PageToNavigate
	{
		get
		{
			return PageToNavigateField;
		}
		set
		{
			PageToNavigateField = value;
		}
	}
}
