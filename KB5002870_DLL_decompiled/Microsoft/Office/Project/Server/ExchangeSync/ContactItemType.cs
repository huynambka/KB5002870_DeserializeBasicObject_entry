using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ContactItemType : ItemType
{
	private string fileAsField;

	private FileAsMappingType fileAsMappingField;

	private bool fileAsMappingFieldSpecified;

	private string displayNameField;

	private string givenNameField;

	private string initialsField;

	private string middleNameField;

	private string nicknameField;

	private CompleteNameType completeNameField;

	private string companyNameField;

	private EmailAddressDictionaryEntryType[] emailAddressesField;

	private PhysicalAddressDictionaryEntryType[] physicalAddressesField;

	private PhoneNumberDictionaryEntryType[] phoneNumbersField;

	private string assistantNameField;

	private DateTime birthdayField;

	private bool birthdayFieldSpecified;

	private string businessHomePageField;

	private string[] childrenField;

	private string[] companiesField;

	private ContactSourceType contactSourceField;

	private bool contactSourceFieldSpecified;

	private string departmentField;

	private string generationField;

	private ImAddressDictionaryEntryType[] imAddressesField;

	private string jobTitleField;

	private string managerField;

	private string mileageField;

	private string officeLocationField;

	private PhysicalAddressIndexType postalAddressIndexField;

	private bool postalAddressIndexFieldSpecified;

	private string professionField;

	private string spouseNameField;

	private string surnameField;

	private DateTime weddingAnniversaryField;

	private bool weddingAnniversaryFieldSpecified;

	private bool hasPictureField;

	private bool hasPictureFieldSpecified;

	public string FileAs
	{
		get
		{
			return fileAsField;
		}
		set
		{
			fileAsField = value;
		}
	}

	public FileAsMappingType FileAsMapping
	{
		get
		{
			return fileAsMappingField;
		}
		set
		{
			fileAsMappingField = value;
		}
	}

	[XmlIgnore]
	public bool FileAsMappingSpecified
	{
		get
		{
			return fileAsMappingFieldSpecified;
		}
		set
		{
			fileAsMappingFieldSpecified = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return displayNameField;
		}
		set
		{
			displayNameField = value;
		}
	}

	public string GivenName
	{
		get
		{
			return givenNameField;
		}
		set
		{
			givenNameField = value;
		}
	}

	public string Initials
	{
		get
		{
			return initialsField;
		}
		set
		{
			initialsField = value;
		}
	}

	public string MiddleName
	{
		get
		{
			return middleNameField;
		}
		set
		{
			middleNameField = value;
		}
	}

	public string Nickname
	{
		get
		{
			return nicknameField;
		}
		set
		{
			nicknameField = value;
		}
	}

	public CompleteNameType CompleteName
	{
		get
		{
			return completeNameField;
		}
		set
		{
			completeNameField = value;
		}
	}

	public string CompanyName
	{
		get
		{
			return companyNameField;
		}
		set
		{
			companyNameField = value;
		}
	}

	[XmlArrayItem("Entry", IsNullable = false)]
	public EmailAddressDictionaryEntryType[] EmailAddresses
	{
		get
		{
			return emailAddressesField;
		}
		set
		{
			emailAddressesField = value;
		}
	}

	[XmlArrayItem("Entry", IsNullable = false)]
	public PhysicalAddressDictionaryEntryType[] PhysicalAddresses
	{
		get
		{
			return physicalAddressesField;
		}
		set
		{
			physicalAddressesField = value;
		}
	}

	[XmlArrayItem("Entry", IsNullable = false)]
	public PhoneNumberDictionaryEntryType[] PhoneNumbers
	{
		get
		{
			return phoneNumbersField;
		}
		set
		{
			phoneNumbersField = value;
		}
	}

	public string AssistantName
	{
		get
		{
			return assistantNameField;
		}
		set
		{
			assistantNameField = value;
		}
	}

	public DateTime Birthday
	{
		get
		{
			return birthdayField;
		}
		set
		{
			birthdayField = value;
		}
	}

	[XmlIgnore]
	public bool BirthdaySpecified
	{
		get
		{
			return birthdayFieldSpecified;
		}
		set
		{
			birthdayFieldSpecified = value;
		}
	}

	[XmlElement(DataType = "anyURI")]
	public string BusinessHomePage
	{
		get
		{
			return businessHomePageField;
		}
		set
		{
			businessHomePageField = value;
		}
	}

	[XmlArrayItem("String", IsNullable = false)]
	public string[] Children
	{
		get
		{
			return childrenField;
		}
		set
		{
			childrenField = value;
		}
	}

	[XmlArrayItem("String", IsNullable = false)]
	public string[] Companies
	{
		get
		{
			return companiesField;
		}
		set
		{
			companiesField = value;
		}
	}

	public ContactSourceType ContactSource
	{
		get
		{
			return contactSourceField;
		}
		set
		{
			contactSourceField = value;
		}
	}

	[XmlIgnore]
	public bool ContactSourceSpecified
	{
		get
		{
			return contactSourceFieldSpecified;
		}
		set
		{
			contactSourceFieldSpecified = value;
		}
	}

	public string Department
	{
		get
		{
			return departmentField;
		}
		set
		{
			departmentField = value;
		}
	}

	public string Generation
	{
		get
		{
			return generationField;
		}
		set
		{
			generationField = value;
		}
	}

	[XmlArrayItem("Entry", IsNullable = false)]
	public ImAddressDictionaryEntryType[] ImAddresses
	{
		get
		{
			return imAddressesField;
		}
		set
		{
			imAddressesField = value;
		}
	}

	public string JobTitle
	{
		get
		{
			return jobTitleField;
		}
		set
		{
			jobTitleField = value;
		}
	}

	public string Manager
	{
		get
		{
			return managerField;
		}
		set
		{
			managerField = value;
		}
	}

	public string Mileage
	{
		get
		{
			return mileageField;
		}
		set
		{
			mileageField = value;
		}
	}

	public string OfficeLocation
	{
		get
		{
			return officeLocationField;
		}
		set
		{
			officeLocationField = value;
		}
	}

	public PhysicalAddressIndexType PostalAddressIndex
	{
		get
		{
			return postalAddressIndexField;
		}
		set
		{
			postalAddressIndexField = value;
		}
	}

	[XmlIgnore]
	public bool PostalAddressIndexSpecified
	{
		get
		{
			return postalAddressIndexFieldSpecified;
		}
		set
		{
			postalAddressIndexFieldSpecified = value;
		}
	}

	public string Profession
	{
		get
		{
			return professionField;
		}
		set
		{
			professionField = value;
		}
	}

	public string SpouseName
	{
		get
		{
			return spouseNameField;
		}
		set
		{
			spouseNameField = value;
		}
	}

	public string Surname
	{
		get
		{
			return surnameField;
		}
		set
		{
			surnameField = value;
		}
	}

	public DateTime WeddingAnniversary
	{
		get
		{
			return weddingAnniversaryField;
		}
		set
		{
			weddingAnniversaryField = value;
		}
	}

	[XmlIgnore]
	public bool WeddingAnniversarySpecified
	{
		get
		{
			return weddingAnniversaryFieldSpecified;
		}
		set
		{
			weddingAnniversaryFieldSpecified = value;
		}
	}

	public bool HasPicture
	{
		get
		{
			return hasPictureField;
		}
		set
		{
			hasPictureField = value;
		}
	}

	[XmlIgnore]
	public bool HasPictureSpecified
	{
		get
		{
			return hasPictureFieldSpecified;
		}
		set
		{
			hasPictureFieldSpecified = value;
		}
	}
}
