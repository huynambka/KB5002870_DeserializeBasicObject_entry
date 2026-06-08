using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "VerifyEmailVerifiedDomainRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class VerifyEmailVerifiedDomainRequest : Request
{
	private string DomainNameField;

	[DataMember]
	public string DomainName
	{
		get
		{
			return DomainNameField;
		}
		set
		{
			DomainNameField = value;
		}
	}
}
