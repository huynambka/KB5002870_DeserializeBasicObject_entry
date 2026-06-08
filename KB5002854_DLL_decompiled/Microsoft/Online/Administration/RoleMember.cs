using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "RoleMember", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RoleMember : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string DisplayNameField;

	private string EmailAddressField;

	private bool? IsLicensedField;

	private DateTime? LastDirSyncTimeField;

	private Guid? ObjectIdField;

	private ProvisioningStatus? OverallProvisioningStatusField;

	private RoleMemberType RoleMemberTypeField;

	private StrongAuthenticationRequirement[] StrongAuthenticationRequirementsField;

	private ValidationStatus? ValidationStatusField;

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
	public string EmailAddress
	{
		get
		{
			return EmailAddressField;
		}
		set
		{
			EmailAddressField = value;
		}
	}

	[DataMember]
	public bool? IsLicensed
	{
		get
		{
			return IsLicensedField;
		}
		set
		{
			IsLicensedField = value;
		}
	}

	[DataMember]
	public DateTime? LastDirSyncTime
	{
		get
		{
			return LastDirSyncTimeField;
		}
		set
		{
			LastDirSyncTimeField = value;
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
	public ProvisioningStatus? OverallProvisioningStatus
	{
		get
		{
			return OverallProvisioningStatusField;
		}
		set
		{
			OverallProvisioningStatusField = value;
		}
	}

	[DataMember]
	public RoleMemberType RoleMemberType
	{
		get
		{
			return RoleMemberTypeField;
		}
		set
		{
			RoleMemberTypeField = value;
		}
	}

	[DataMember]
	public StrongAuthenticationRequirement[] StrongAuthenticationRequirements
	{
		get
		{
			return StrongAuthenticationRequirementsField;
		}
		set
		{
			StrongAuthenticationRequirementsField = value;
		}
	}

	[DataMember]
	public ValidationStatus? ValidationStatus
	{
		get
		{
			return ValidationStatusField;
		}
		set
		{
			ValidationStatusField = value;
		}
	}
}
