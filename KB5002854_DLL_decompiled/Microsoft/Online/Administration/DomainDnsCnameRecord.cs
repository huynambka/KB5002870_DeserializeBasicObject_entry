using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainDnsCnameRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainDnsCnameRecord : DomainDnsRecord
{
	private string CanonicalNameField;

	[DataMember]
	public string CanonicalName
	{
		get
		{
			return CanonicalNameField;
		}
		set
		{
			CanonicalNameField = value;
		}
	}
}
