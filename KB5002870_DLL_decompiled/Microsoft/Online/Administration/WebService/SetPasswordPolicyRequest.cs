using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetPasswordPolicyRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetPasswordPolicyRequest : Request
{
	private string DomainNameField;

	private PasswordPolicy PolicyField;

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

	[DataMember]
	public PasswordPolicy Policy
	{
		get
		{
			return PolicyField;
		}
		set
		{
			PolicyField = value;
		}
	}
}
