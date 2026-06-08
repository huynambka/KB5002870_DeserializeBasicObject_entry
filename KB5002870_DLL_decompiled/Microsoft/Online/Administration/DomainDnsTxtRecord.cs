using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainDnsTxtRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainDnsTxtRecord : DomainDnsRecord
{
	private string TextField;

	[DataMember]
	public string Text
	{
		get
		{
			return TextField;
		}
		set
		{
			TextField = value;
		}
	}
}
