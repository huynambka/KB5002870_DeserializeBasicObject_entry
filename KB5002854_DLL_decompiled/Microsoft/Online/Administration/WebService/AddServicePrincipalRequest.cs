using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "AddServicePrincipalRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AddServicePrincipalRequest : Request
{
	private bool? AccountEnabledField;

	private RedirectUri[] AddressesField;

	private Guid? AppPrincipalIdField;

	private ServicePrincipalCredential[] CredentialsField;

	private string DisplayNameField;

	private string[] ServicePrincipalNamesField;

	private bool? TrustedForDelegationField;

	[DataMember]
	public bool? AccountEnabled
	{
		get
		{
			return AccountEnabledField;
		}
		set
		{
			AccountEnabledField = value;
		}
	}

	[DataMember]
	public RedirectUri[] Addresses
	{
		get
		{
			return AddressesField;
		}
		set
		{
			AddressesField = value;
		}
	}

	[DataMember]
	public Guid? AppPrincipalId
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
	public string DisplayName
	{
		get
		{
			return DisplayNameField;
		}
		set
		{
			DisplayNameField = value;
		}
	}

	[DataMember]
	public string[] ServicePrincipalNames
	{
		get
		{
			return ServicePrincipalNamesField;
		}
		set
		{
			ServicePrincipalNamesField = value;
		}
	}

	[DataMember]
	public bool? TrustedForDelegation
	{
		get
		{
			return TrustedForDelegationField;
		}
		set
		{
			TrustedForDelegationField = value;
		}
	}
}
