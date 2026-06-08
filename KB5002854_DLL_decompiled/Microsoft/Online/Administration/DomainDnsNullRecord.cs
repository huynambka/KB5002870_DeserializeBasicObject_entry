using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainDnsNullRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainDnsNullRecord : DomainDnsRecord
{
	private DomainDnsRecordError ErrorField;

	[DataMember]
	public DomainDnsRecordError Error
	{
		get
		{
			return ErrorField;
		}
		set
		{
			ErrorField = value;
		}
	}
}
