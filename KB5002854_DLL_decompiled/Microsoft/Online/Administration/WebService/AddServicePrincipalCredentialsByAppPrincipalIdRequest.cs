using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "AddServicePrincipalCredentialsByAppPrincipalIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AddServicePrincipalCredentialsByAppPrincipalIdRequest : Request
{
	private Guid AppPrincipalIdField;

	private ServicePrincipalCredential[] CredentialsField;

	private bool? MsodsAsKeyStoreField;

	[DataMember]
	public Guid AppPrincipalId
	{
		get
		{
			return AppPrincipalIdField;
		}
		set
		{
			AppPrincipalIdField = value;
		}
	}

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
}
