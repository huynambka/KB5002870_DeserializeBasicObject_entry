using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "Contact", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class Contact : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string CityField;

	private string CompanyNameField;

	private string CountryField;

	private string DepartmentField;

	private DirSyncProvisioningError[] DirSyncProvisioningErrorsField;

	private string DisplayNameField;

	private string EmailAddressField;

	private ValidationError[] ErrorsField;

	private string FaxField;

	private string FirstNameField;

	private DateTime? LastDirSyncTimeField;

	private string LastNameField;

	private string MobilePhoneField;

	private Guid? ObjectIdField;

	private string OfficeField;

	private string PhoneNumberField;

	private string PostalCodeField;

	private string[] ProxyAddressesField;

	private string StateField;

	private string StreetAddressField;

	private string TitleField;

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
	public string City
	{
		get
		{
			return CityField;
		}
		set
		{
			CityField = value;
		}
	}

	[DataMember]
	public string CompanyName
	{
		get
		{
			return CompanyNameField;
		}
		set
		{
			CompanyNameField = value;
		}
	}

	[DataMember]
	public string Country
	{
		get
		{
			return CountryField;
		}
		set
		{
			CountryField = value;
		}
	}

	[DataMember]
	public string Department
	{
		get
		{
			return DepartmentField;
		}
		set
		{
			DepartmentField = value;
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
	public string Fax
	{
		get
		{
			return FaxField;
		}
		set
		{
			FaxField = value;
		}
	}

	[DataMember]
	public string FirstName
	{
		get
		{
			return FirstNameField;
		}
		set
		{
			FirstNameField = value;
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
	public string LastName
	{
		get
		{
			return LastNameField;
		}
		set
		{
			LastNameField = value;
		}
	}

	[DataMember]
	public string MobilePhone
	{
		get
		{
			return MobilePhoneField;
		}
		set
		{
			MobilePhoneField = value;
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
	public string Office
	{
		get
		{
			return OfficeField;
		}
		set
		{
			OfficeField = value;
		}
	}

	[DataMember]
	public string PhoneNumber
	{
		get
		{
			return PhoneNumberField;
		}
		set
		{
			PhoneNumberField = value;
		}
	}

	[DataMember]
	public string PostalCode
	{
		get
		{
			return PostalCodeField;
		}
		set
		{
			PostalCodeField = value;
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
	public string State
	{
		get
		{
			return StateField;
		}
		set
		{
			StateField = value;
		}
	}

	[DataMember]
	public string StreetAddress
	{
		get
		{
			return StreetAddressField;
		}
		set
		{
			StreetAddressField = value;
		}
	}

	[DataMember]
	public string Title
	{
		get
		{
			return TitleField;
		}
		set
		{
			TitleField = value;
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
