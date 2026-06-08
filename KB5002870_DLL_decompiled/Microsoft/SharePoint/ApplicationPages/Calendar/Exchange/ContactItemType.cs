using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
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

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlElement(Order = 3)]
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

	[XmlElement(Order = 4)]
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

	[XmlElement(Order = 5)]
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

	[XmlElement(Order = 6)]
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

	[XmlElement(Order = 7)]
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

	[XmlElement(Order = 8)]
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

	[XmlArray(Order = 9)]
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

	[XmlArray(Order = 10)]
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

	[XmlArray(Order = 11)]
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

	[XmlElement(Order = 12)]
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

	[XmlElement(Order = 13)]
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

	[XmlElement(DataType = "anyURI", Order = 14)]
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

	[XmlArray(Order = 15)]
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

	[XmlArray(Order = 16)]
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

	[XmlElement(Order = 17)]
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

	[XmlElement(Order = 18)]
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

	[XmlElement(Order = 19)]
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

	[XmlArray(Order = 20)]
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

	[XmlElement(Order = 21)]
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

	[XmlElement(Order = 22)]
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

	[XmlElement(Order = 23)]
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

	[XmlElement(Order = 24)]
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

	[XmlElement(Order = 25)]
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

	[XmlElement(Order = 26)]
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

	[XmlElement(Order = 27)]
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

	[XmlElement(Order = 28)]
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

	[XmlElement(Order = 29)]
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
}
