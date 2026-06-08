using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "Entitlement", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class Entitlement : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string ClaimValueField;

	private string DefinitionField;

	private string DescriptionField;

	private int EntitlementEncodingVersionField;

	private Guid EntitlementIdField;

	private bool IsDisabledField;

	private string NameField;

	private string UserConsentDescriptionField;

	private string UserConsentDisplayNameField;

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
	public string ClaimValue
	{
		get
		{
			return ClaimValueField;
		}
		set
		{
			ClaimValueField = value;
		}
	}

	[DataMember]
	public string Definition
	{
		get
		{
			return DefinitionField;
		}
		set
		{
			DefinitionField = value;
		}
	}

	[DataMember]
	public string Description
	{
		get
		{
			return DescriptionField;
		}
		set
		{
			DescriptionField = value;
		}
	}

	[DataMember]
	public int EntitlementEncodingVersion
	{
		get
		{
			return EntitlementEncodingVersionField;
		}
		set
		{
			EntitlementEncodingVersionField = value;
		}
	}

	[DataMember]
	public Guid EntitlementId
	{
		get
		{
			return EntitlementIdField;
		}
		set
		{
			EntitlementIdField = value;
		}
	}

	[DataMember]
	public bool IsDisabled
	{
		get
		{
			return IsDisabledField;
		}
		set
		{
			IsDisabledField = value;
		}
	}

	[DataMember]
	public string Name
	{
		get
		{
			return NameField;
		}
		set
		{
			NameField = value;
		}
	}

	[DataMember]
	public string UserConsentDescription
	{
		get
		{
			return UserConsentDescriptionField;
		}
		set
		{
			UserConsentDescriptionField = value;
		}
	}

	[DataMember]
	public string UserConsentDisplayName
	{
		get
		{
			return UserConsentDisplayNameField;
		}
		set
		{
			UserConsentDisplayNameField = value;
		}
	}
}
