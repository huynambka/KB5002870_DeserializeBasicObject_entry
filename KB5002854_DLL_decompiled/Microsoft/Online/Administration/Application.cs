using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "Application", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class Application : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private Guid? ApplicationIdField;

	private byte[][] AsymmetricKeyField;

	private bool AvailableToOtherTenantsField;

	private string DisplayNameField;

	private Entitlement[] EntitlementField;

	private string HomepageField;

	private string[] IdentifierUrisField;

	private Guid[] KeyGroupIdField;

	private byte[] MainLogoField;

	private bool MicrosoftPolicyGroupField;

	private bool PublicClientField;

	private string[] ReplyUrlsField;

	private Guid? TenantIdField;

	private bool UseEmailBasedDiscoveryUxField;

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
	public Guid? ApplicationId
	{
		get
		{
			return ApplicationIdField;
		}
		set
		{
			ApplicationIdField = value;
		}
	}

	[DataMember]
	public byte[][] AsymmetricKey
	{
		get
		{
			return AsymmetricKeyField;
		}
		set
		{
			AsymmetricKeyField = value;
		}
	}

	[DataMember]
	public bool AvailableToOtherTenants
	{
		get
		{
			return AvailableToOtherTenantsField;
		}
		set
		{
			AvailableToOtherTenantsField = value;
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
	public Entitlement[] Entitlement
	{
		get
		{
			return EntitlementField;
		}
		set
		{
			EntitlementField = value;
		}
	}

	[DataMember]
	public string Homepage
	{
		get
		{
			return HomepageField;
		}
		set
		{
			HomepageField = value;
		}
	}

	[DataMember]
	public string[] IdentifierUris
	{
		get
		{
			return IdentifierUrisField;
		}
		set
		{
			IdentifierUrisField = value;
		}
	}

	[DataMember]
	public Guid[] KeyGroupId
	{
		get
		{
			return KeyGroupIdField;
		}
		set
		{
			KeyGroupIdField = value;
		}
	}

	[DataMember]
	public byte[] MainLogo
	{
		get
		{
			return MainLogoField;
		}
		set
		{
			MainLogoField = value;
		}
	}

	[DataMember]
	public bool MicrosoftPolicyGroup
	{
		get
		{
			return MicrosoftPolicyGroupField;
		}
		set
		{
			MicrosoftPolicyGroupField = value;
		}
	}

	[DataMember]
	public bool PublicClient
	{
		get
		{
			return PublicClientField;
		}
		set
		{
			PublicClientField = value;
		}
	}

	[DataMember]
	public string[] ReplyUrls
	{
		get
		{
			return ReplyUrlsField;
		}
		set
		{
			ReplyUrlsField = value;
		}
	}

	[DataMember]
	public Guid? TenantId
	{
		get
		{
			return TenantIdField;
		}
		set
		{
			TenantIdField = value;
		}
	}

	[DataMember]
	public bool UseEmailBasedDiscoveryUx
	{
		get
		{
			return UseEmailBasedDiscoveryUxField;
		}
		set
		{
			UseEmailBasedDiscoveryUxField = value;
		}
	}
}
