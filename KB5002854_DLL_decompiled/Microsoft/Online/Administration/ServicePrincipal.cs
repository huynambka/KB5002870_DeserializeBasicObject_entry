using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ServicePrincipal", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(ServicePrincipalExtended))]
internal class ServicePrincipal : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private bool? AccountEnabledField;

	private RedirectUri[] AddressesField;

	private Guid? AppPrincipalIdField;

	private string DisplayNameField;

	private Guid? ObjectIdField;

	private string[] ServicePrincipalNamesField;

	private bool? TrustedForDelegationField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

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
	public Guid? ObjectId
	{
		get
		{
			return ObjectIdField;
		}
		set
		{
			ObjectIdField = value;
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
