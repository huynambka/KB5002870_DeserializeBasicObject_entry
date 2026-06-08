using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "AddApplicationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AddApplicationRequest : Request
{
	private Application ApplicationField;

	private ServicePrincipalCredential[] ApplicationCredentialsField;

	[DataMember]
	public Application Application
	{
		get
		{
			return ApplicationField;
		}
		set
		{
			ApplicationField = value;
		}
	}

	[DataMember]
	public ServicePrincipalCredential[] ApplicationCredentials
	{
		get
		{
			return ApplicationCredentialsField;
		}
		set
		{
			ApplicationCredentialsField = value;
		}
	}
}
