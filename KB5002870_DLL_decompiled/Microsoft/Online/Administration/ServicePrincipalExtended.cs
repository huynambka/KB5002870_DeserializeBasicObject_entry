using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ServicePrincipalExtended", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ServicePrincipalExtended : ServicePrincipal
{
	private ServicePrincipalCredential[] CredentialsField;

	[DataMember]
	public ServicePrincipalCredential[] Credentials
	{
		get
		{
			return CredentialsField;
		}
		set
		{
			CredentialsField = value;
		}
	}
}
