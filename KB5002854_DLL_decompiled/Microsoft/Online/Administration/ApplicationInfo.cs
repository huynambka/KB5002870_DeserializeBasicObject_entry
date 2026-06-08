using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ApplicationInfo", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ApplicationInfo : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private Guid ApplicationIdField;

	private bool AvailableToOtherTenantsField;

	private string DisplayNameField;

	private string HomepageField;

	private string[] IdentifierUrisField;

	private byte[] MainLogoField;

	private string PublisherNameField;

	private string[] ReplyUrlsField;

	private Guid TenantIdField;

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
	public Guid ApplicationId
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
	public string PublisherName
	{
		get
		{
			return PublisherNameField;
		}
		set
		{
			PublisherNameField = value;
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
	public Guid TenantId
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
}
