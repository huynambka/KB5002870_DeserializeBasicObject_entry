using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListDomainsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListDomainsRequest : Request
{
	private DomainSearchFilter SearchFilterField;

	[DataMember]
	public DomainSearchFilter SearchFilter
	{
		get
		{
			return SearchFilterField;
		}
		set
		{
			SearchFilterField = value;
		}
	}
}
