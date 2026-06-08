using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "AddServicePrincipalCredentialsBySpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AddServicePrincipalCredentialsBySpnRequest : Request
{
	private ServicePrincipalCredential[] CredentialsField;

	private bool? MsodsAsKeyStoreField;

	private string ServicePrincipalNameField;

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

	[DataMember]
	public bool? MsodsAsKeyStore
	{
		get
		{
			return MsodsAsKeyStoreField;
		}
		set
		{
			MsodsAsKeyStoreField = value;
		}
	}

	[DataMember]
	public string ServicePrincipalName
	{
		get
		{
			return ServicePrincipalNameField;
		}
		set
		{
			ServicePrincipalNameField = value;
		}
	}
}
