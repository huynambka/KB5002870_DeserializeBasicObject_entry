using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "Group", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class Group : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string CommonNameField;

	private string DescriptionField;

	private DirSyncProvisioningError[] DirSyncProvisioningErrorsField;

	private string DisplayNameField;

	private string EmailAddressField;

	private ValidationError[] ErrorsField;

	private GroupType? GroupTypeField;

	private bool? IsSystemField;

	private DateTime? LastDirSyncTimeField;

	private AccountSkuIdentifier[] LicensesField;

	private string ManagedByField;

	private Guid? ObjectIdField;

	private string[] ProxyAddressesField;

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
	public string CommonName
	{
		get
		{
			return CommonNameField;
		}
		set
		{
			CommonNameField = value;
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
	public DirSyncProvisioningError[] DirSyncProvisioningErrors
	{
		get
		{
			return DirSyncProvisioningErrorsField;
		}
		set
		{
			DirSyncProvisioningErrorsField = value;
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
	public ValidationError[] Errors
	{
		get
		{
			return ErrorsField;
		}
		set
		{
			ErrorsField = value;
		}
	}

	[DataMember]
	public GroupType? GroupType
	{
		get
		{
			return GroupTypeField;
		}
		set
		{
			GroupTypeField = value;
		}
	}

	[DataMember]
	public bool? IsSystem
	{
		get
		{
			return IsSystemField;
		}
		set
		{
			IsSystemField = value;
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
	public AccountSkuIdentifier[] Licenses
	{
		get
		{
			return LicensesField;
		}
		set
		{
			LicensesField = value;
		}
	}

	[DataMember]
	public string ManagedBy
	{
		get
		{
			return ManagedByField;
		}
		set
		{
			ManagedByField = value;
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
	public string[] ProxyAddresses
	{
		get
		{
			return ProxyAddressesField;
		}
		set
		{
			ProxyAddressesField = value;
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
