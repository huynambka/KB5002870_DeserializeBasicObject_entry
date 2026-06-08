using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DE9 RID: 3561
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[Serializable]
	public class ContactItemType : ItemType
	{
		// Token: 0x17002E11 RID: 11793
		// (get) Token: 0x060098B1 RID: 39089 RVA: 0x00409757 File Offset: 0x00407957
		// (set) Token: 0x060098B2 RID: 39090 RVA: 0x0040975F File Offset: 0x0040795F
		[XmlElement(Order = 0)]
		public string FileAs
		{
			get
			{
				return this.fileAsField;
			}
			set
			{
				this.fileAsField = value;
			}
		}

		// Token: 0x17002E12 RID: 11794
		// (get) Token: 0x060098B3 RID: 39091 RVA: 0x00409768 File Offset: 0x00407968
		// (set) Token: 0x060098B4 RID: 39092 RVA: 0x00409770 File Offset: 0x00407970
		[XmlElement(Order = 1)]
		public FileAsMappingType FileAsMapping
		{
			get
			{
				return this.fileAsMappingField;
			}
			set
			{
				this.fileAsMappingField = value;
			}
		}

		// Token: 0x17002E13 RID: 11795
		// (get) Token: 0x060098B5 RID: 39093 RVA: 0x00409779 File Offset: 0x00407979
		// (set) Token: 0x060098B6 RID: 39094 RVA: 0x00409781 File Offset: 0x00407981
		[XmlIgnore]
		public bool FileAsMappingSpecified
		{
			get
			{
				return this.fileAsMappingFieldSpecified;
			}
			set
			{
				this.fileAsMappingFieldSpecified = value;
			}
		}

		// Token: 0x17002E14 RID: 11796
		// (get) Token: 0x060098B7 RID: 39095 RVA: 0x0040978A File Offset: 0x0040798A
		// (set) Token: 0x060098B8 RID: 39096 RVA: 0x00409792 File Offset: 0x00407992
		[XmlElement(Order = 2)]
		public string DisplayName
		{
			get
			{
				return this.displayNameField;
			}
			set
			{
				this.displayNameField = value;
			}
		}

		// Token: 0x17002E15 RID: 11797
		// (get) Token: 0x060098B9 RID: 39097 RVA: 0x0040979B File Offset: 0x0040799B
		// (set) Token: 0x060098BA RID: 39098 RVA: 0x004097A3 File Offset: 0x004079A3
		[XmlElement(Order = 3)]
		public string GivenName
		{
			get
			{
				return this.givenNameField;
			}
			set
			{
				this.givenNameField = value;
			}
		}

		// Token: 0x17002E16 RID: 11798
		// (get) Token: 0x060098BB RID: 39099 RVA: 0x004097AC File Offset: 0x004079AC
		// (set) Token: 0x060098BC RID: 39100 RVA: 0x004097B4 File Offset: 0x004079B4
		[XmlElement(Order = 4)]
		public string Initials
		{
			get
			{
				return this.initialsField;
			}
			set
			{
				this.initialsField = value;
			}
		}

		// Token: 0x17002E17 RID: 11799
		// (get) Token: 0x060098BD RID: 39101 RVA: 0x004097BD File Offset: 0x004079BD
		// (set) Token: 0x060098BE RID: 39102 RVA: 0x004097C5 File Offset: 0x004079C5
		[XmlElement(Order = 5)]
		public string MiddleName
		{
			get
			{
				return this.middleNameField;
			}
			set
			{
				this.middleNameField = value;
			}
		}

		// Token: 0x17002E18 RID: 11800
		// (get) Token: 0x060098BF RID: 39103 RVA: 0x004097CE File Offset: 0x004079CE
		// (set) Token: 0x060098C0 RID: 39104 RVA: 0x004097D6 File Offset: 0x004079D6
		[XmlElement(Order = 6)]
		public string Nickname
		{
			get
			{
				return this.nicknameField;
			}
			set
			{
				this.nicknameField = value;
			}
		}

		// Token: 0x17002E19 RID: 11801
		// (get) Token: 0x060098C1 RID: 39105 RVA: 0x004097DF File Offset: 0x004079DF
		// (set) Token: 0x060098C2 RID: 39106 RVA: 0x004097E7 File Offset: 0x004079E7
		[XmlElement(Order = 7)]
		public CompleteNameType CompleteName
		{
			get
			{
				return this.completeNameField;
			}
			set
			{
				this.completeNameField = value;
			}
		}

		// Token: 0x17002E1A RID: 11802
		// (get) Token: 0x060098C3 RID: 39107 RVA: 0x004097F0 File Offset: 0x004079F0
		// (set) Token: 0x060098C4 RID: 39108 RVA: 0x004097F8 File Offset: 0x004079F8
		[XmlElement(Order = 8)]
		public string CompanyName
		{
			get
			{
				return this.companyNameField;
			}
			set
			{
				this.companyNameField = value;
			}
		}

		// Token: 0x17002E1B RID: 11803
		// (get) Token: 0x060098C5 RID: 39109 RVA: 0x00409801 File Offset: 0x00407A01
		// (set) Token: 0x060098C6 RID: 39110 RVA: 0x00409809 File Offset: 0x00407A09
		[XmlArray(Order = 9)]
		[XmlArrayItem("Entry", IsNullable = false)]
		public EmailAddressDictionaryEntryType[] EmailAddresses
		{
			get
			{
				return this.emailAddressesField;
			}
			set
			{
				this.emailAddressesField = value;
			}
		}

		// Token: 0x17002E1C RID: 11804
		// (get) Token: 0x060098C7 RID: 39111 RVA: 0x00409812 File Offset: 0x00407A12
		// (set) Token: 0x060098C8 RID: 39112 RVA: 0x0040981A File Offset: 0x00407A1A
		[XmlArrayItem("Entry", IsNullable = false)]
		[XmlArray(Order = 10)]
		public PhysicalAddressDictionaryEntryType[] PhysicalAddresses
		{
			get
			{
				return this.physicalAddressesField;
			}
			set
			{
				this.physicalAddressesField = value;
			}
		}

		// Token: 0x17002E1D RID: 11805
		// (get) Token: 0x060098C9 RID: 39113 RVA: 0x00409823 File Offset: 0x00407A23
		// (set) Token: 0x060098CA RID: 39114 RVA: 0x0040982B File Offset: 0x00407A2B
		[XmlArray(Order = 11)]
		[XmlArrayItem("Entry", IsNullable = false)]
		public PhoneNumberDictionaryEntryType[] PhoneNumbers
		{
			get
			{
				return this.phoneNumbersField;
			}
			set
			{
				this.phoneNumbersField = value;
			}
		}

		// Token: 0x17002E1E RID: 11806
		// (get) Token: 0x060098CB RID: 39115 RVA: 0x00409834 File Offset: 0x00407A34
		// (set) Token: 0x060098CC RID: 39116 RVA: 0x0040983C File Offset: 0x00407A3C
		[XmlElement(Order = 12)]
		public string AssistantName
		{
			get
			{
				return this.assistantNameField;
			}
			set
			{
				this.assistantNameField = value;
			}
		}

		// Token: 0x17002E1F RID: 11807
		// (get) Token: 0x060098CD RID: 39117 RVA: 0x00409845 File Offset: 0x00407A45
		// (set) Token: 0x060098CE RID: 39118 RVA: 0x0040984D File Offset: 0x00407A4D
		[XmlElement(Order = 13)]
		public DateTime Birthday
		{
			get
			{
				return this.birthdayField;
			}
			set
			{
				this.birthdayField = value;
			}
		}

		// Token: 0x17002E20 RID: 11808
		// (get) Token: 0x060098CF RID: 39119 RVA: 0x00409856 File Offset: 0x00407A56
		// (set) Token: 0x060098D0 RID: 39120 RVA: 0x0040985E File Offset: 0x00407A5E
		[XmlIgnore]
		public bool BirthdaySpecified
		{
			get
			{
				return this.birthdayFieldSpecified;
			}
			set
			{
				this.birthdayFieldSpecified = value;
			}
		}

		// Token: 0x17002E21 RID: 11809
		// (get) Token: 0x060098D1 RID: 39121 RVA: 0x00409867 File Offset: 0x00407A67
		// (set) Token: 0x060098D2 RID: 39122 RVA: 0x0040986F File Offset: 0x00407A6F
		[XmlElement(DataType = "anyURI", Order = 14)]
		public string BusinessHomePage
		{
			get
			{
				return this.businessHomePageField;
			}
			set
			{
				this.businessHomePageField = value;
			}
		}

		// Token: 0x17002E22 RID: 11810
		// (get) Token: 0x060098D3 RID: 39123 RVA: 0x00409878 File Offset: 0x00407A78
		// (set) Token: 0x060098D4 RID: 39124 RVA: 0x00409880 File Offset: 0x00407A80
		[XmlArrayItem("String", IsNullable = false)]
		[XmlArray(Order = 15)]
		public string[] Children
		{
			get
			{
				return this.childrenField;
			}
			set
			{
				this.childrenField = value;
			}
		}

		// Token: 0x17002E23 RID: 11811
		// (get) Token: 0x060098D5 RID: 39125 RVA: 0x00409889 File Offset: 0x00407A89
		// (set) Token: 0x060098D6 RID: 39126 RVA: 0x00409891 File Offset: 0x00407A91
		[XmlArrayItem("String", IsNullable = false)]
		[XmlArray(Order = 16)]
		public string[] Companies
		{
			get
			{
				return this.companiesField;
			}
			set
			{
				this.companiesField = value;
			}
		}

		// Token: 0x17002E24 RID: 11812
		// (get) Token: 0x060098D7 RID: 39127 RVA: 0x0040989A File Offset: 0x00407A9A
		// (set) Token: 0x060098D8 RID: 39128 RVA: 0x004098A2 File Offset: 0x00407AA2
		[XmlElement(Order = 17)]
		public ContactSourceType ContactSource
		{
			get
			{
				return this.contactSourceField;
			}
			set
			{
				this.contactSourceField = value;
			}
		}

		// Token: 0x17002E25 RID: 11813
		// (get) Token: 0x060098D9 RID: 39129 RVA: 0x004098AB File Offset: 0x00407AAB
		// (set) Token: 0x060098DA RID: 39130 RVA: 0x004098B3 File Offset: 0x00407AB3
		[XmlIgnore]
		public bool ContactSourceSpecified
		{
			get
			{
				return this.contactSourceFieldSpecified;
			}
			set
			{
				this.contactSourceFieldSpecified = value;
			}
		}

		// Token: 0x17002E26 RID: 11814
		// (get) Token: 0x060098DB RID: 39131 RVA: 0x004098BC File Offset: 0x00407ABC
		// (set) Token: 0x060098DC RID: 39132 RVA: 0x004098C4 File Offset: 0x00407AC4
		[XmlElement(Order = 18)]
		public string Department
		{
			get
			{
				return this.departmentField;
			}
			set
			{
				this.departmentField = value;
			}
		}

		// Token: 0x17002E27 RID: 11815
		// (get) Token: 0x060098DD RID: 39133 RVA: 0x004098CD File Offset: 0x00407ACD
		// (set) Token: 0x060098DE RID: 39134 RVA: 0x004098D5 File Offset: 0x00407AD5
		[XmlElement(Order = 19)]
		public string Generation
		{
			get
			{
				return this.generationField;
			}
			set
			{
				this.generationField = value;
			}
		}

		// Token: 0x17002E28 RID: 11816
		// (get) Token: 0x060098DF RID: 39135 RVA: 0x004098DE File Offset: 0x00407ADE
		// (set) Token: 0x060098E0 RID: 39136 RVA: 0x004098E6 File Offset: 0x00407AE6
		[XmlArrayItem("Entry", IsNullable = false)]
		[XmlArray(Order = 20)]
		public ImAddressDictionaryEntryType[] ImAddresses
		{
			get
			{
				return this.imAddressesField;
			}
			set
			{
				this.imAddressesField = value;
			}
		}

		// Token: 0x17002E29 RID: 11817
		// (get) Token: 0x060098E1 RID: 39137 RVA: 0x004098EF File Offset: 0x00407AEF
		// (set) Token: 0x060098E2 RID: 39138 RVA: 0x004098F7 File Offset: 0x00407AF7
		[XmlElement(Order = 21)]
		public string JobTitle
		{
			get
			{
				return this.jobTitleField;
			}
			set
			{
				this.jobTitleField = value;
			}
		}

		// Token: 0x17002E2A RID: 11818
		// (get) Token: 0x060098E3 RID: 39139 RVA: 0x00409900 File Offset: 0x00407B00
		// (set) Token: 0x060098E4 RID: 39140 RVA: 0x00409908 File Offset: 0x00407B08
		[XmlElement(Order = 22)]
		public string Manager
		{
			get
			{
				return this.managerField;
			}
			set
			{
				this.managerField = value;
			}
		}

		// Token: 0x17002E2B RID: 11819
		// (get) Token: 0x060098E5 RID: 39141 RVA: 0x00409911 File Offset: 0x00407B11
		// (set) Token: 0x060098E6 RID: 39142 RVA: 0x00409919 File Offset: 0x00407B19
		[XmlElement(Order = 23)]
		public string Mileage
		{
			get
			{
				return this.mileageField;
			}
			set
			{
				this.mileageField = value;
			}
		}

		// Token: 0x17002E2C RID: 11820
		// (get) Token: 0x060098E7 RID: 39143 RVA: 0x00409922 File Offset: 0x00407B22
		// (set) Token: 0x060098E8 RID: 39144 RVA: 0x0040992A File Offset: 0x00407B2A
		[XmlElement(Order = 24)]
		public string OfficeLocation
		{
			get
			{
				return this.officeLocationField;
			}
			set
			{
				this.officeLocationField = value;
			}
		}

		// Token: 0x17002E2D RID: 11821
		// (get) Token: 0x060098E9 RID: 39145 RVA: 0x00409933 File Offset: 0x00407B33
		// (set) Token: 0x060098EA RID: 39146 RVA: 0x0040993B File Offset: 0x00407B3B
		[XmlElement(Order = 25)]
		public PhysicalAddressIndexType PostalAddressIndex
		{
			get
			{
				return this.postalAddressIndexField;
			}
			set
			{
				this.postalAddressIndexField = value;
			}
		}

		// Token: 0x17002E2E RID: 11822
		// (get) Token: 0x060098EB RID: 39147 RVA: 0x00409944 File Offset: 0x00407B44
		// (set) Token: 0x060098EC RID: 39148 RVA: 0x0040994C File Offset: 0x00407B4C
		[XmlIgnore]
		public bool PostalAddressIndexSpecified
		{
			get
			{
				return this.postalAddressIndexFieldSpecified;
			}
			set
			{
				this.postalAddressIndexFieldSpecified = value;
			}
		}

		// Token: 0x17002E2F RID: 11823
		// (get) Token: 0x060098ED RID: 39149 RVA: 0x00409955 File Offset: 0x00407B55
		// (set) Token: 0x060098EE RID: 39150 RVA: 0x0040995D File Offset: 0x00407B5D
		[XmlElement(Order = 26)]
		public string Profession
		{
			get
			{
				return this.professionField;
			}
			set
			{
				this.professionField = value;
			}
		}

		// Token: 0x17002E30 RID: 11824
		// (get) Token: 0x060098EF RID: 39151 RVA: 0x00409966 File Offset: 0x00407B66
		// (set) Token: 0x060098F0 RID: 39152 RVA: 0x0040996E File Offset: 0x00407B6E
		[XmlElement(Order = 27)]
		public string SpouseName
		{
			get
			{
				return this.spouseNameField;
			}
			set
			{
				this.spouseNameField = value;
			}
		}

		// Token: 0x17002E31 RID: 11825
		// (get) Token: 0x060098F1 RID: 39153 RVA: 0x00409977 File Offset: 0x00407B77
		// (set) Token: 0x060098F2 RID: 39154 RVA: 0x0040997F File Offset: 0x00407B7F
		[XmlElement(Order = 28)]
		public string Surname
		{
			get
			{
				return this.surnameField;
			}
			set
			{
				this.surnameField = value;
			}
		}

		// Token: 0x17002E32 RID: 11826
		// (get) Token: 0x060098F3 RID: 39155 RVA: 0x00409988 File Offset: 0x00407B88
		// (set) Token: 0x060098F4 RID: 39156 RVA: 0x00409990 File Offset: 0x00407B90
		[XmlElement(Order = 29)]
		public DateTime WeddingAnniversary
		{
			get
			{
				return this.weddingAnniversaryField;
			}
			set
			{
				this.weddingAnniversaryField = value;
			}
		}

		// Token: 0x17002E33 RID: 11827
		// (get) Token: 0x060098F5 RID: 39157 RVA: 0x00409999 File Offset: 0x00407B99
		// (set) Token: 0x060098F6 RID: 39158 RVA: 0x004099A1 File Offset: 0x00407BA1
		[XmlIgnore]
		public bool WeddingAnniversarySpecified
		{
			get
			{
				return this.weddingAnniversaryFieldSpecified;
			}
			set
			{
				this.weddingAnniversaryFieldSpecified = value;
			}
		}

		// Token: 0x0400563A RID: 22074
		private string fileAsField;

		// Token: 0x0400563B RID: 22075
		private FileAsMappingType fileAsMappingField;

		// Token: 0x0400563C RID: 22076
		private bool fileAsMappingFieldSpecified;

		// Token: 0x0400563D RID: 22077
		private string displayNameField;

		// Token: 0x0400563E RID: 22078
		private string givenNameField;

		// Token: 0x0400563F RID: 22079
		private string initialsField;

		// Token: 0x04005640 RID: 22080
		private string middleNameField;

		// Token: 0x04005641 RID: 22081
		private string nicknameField;

		// Token: 0x04005642 RID: 22082
		private CompleteNameType completeNameField;

		// Token: 0x04005643 RID: 22083
		private string companyNameField;

		// Token: 0x04005644 RID: 22084
		private EmailAddressDictionaryEntryType[] emailAddressesField;

		// Token: 0x04005645 RID: 22085
		private PhysicalAddressDictionaryEntryType[] physicalAddressesField;

		// Token: 0x04005646 RID: 22086
		private PhoneNumberDictionaryEntryType[] phoneNumbersField;

		// Token: 0x04005647 RID: 22087
		private string assistantNameField;

		// Token: 0x04005648 RID: 22088
		private DateTime birthdayField;

		// Token: 0x04005649 RID: 22089
		private bool birthdayFieldSpecified;

		// Token: 0x0400564A RID: 22090
		private string businessHomePageField;

		// Token: 0x0400564B RID: 22091
		private string[] childrenField;

		// Token: 0x0400564C RID: 22092
		private string[] companiesField;

		// Token: 0x0400564D RID: 22093
		private ContactSourceType contactSourceField;

		// Token: 0x0400564E RID: 22094
		private bool contactSourceFieldSpecified;

		// Token: 0x0400564F RID: 22095
		private string departmentField;

		// Token: 0x04005650 RID: 22096
		private string generationField;

		// Token: 0x04005651 RID: 22097
		private ImAddressDictionaryEntryType[] imAddressesField;

		// Token: 0x04005652 RID: 22098
		private string jobTitleField;

		// Token: 0x04005653 RID: 22099
		private string managerField;

		// Token: 0x04005654 RID: 22100
		private string mileageField;

		// Token: 0x04005655 RID: 22101
		private string officeLocationField;

		// Token: 0x04005656 RID: 22102
		private PhysicalAddressIndexType postalAddressIndexField;

		// Token: 0x04005657 RID: 22103
		private bool postalAddressIndexFieldSpecified;

		// Token: 0x04005658 RID: 22104
		private string professionField;

		// Token: 0x04005659 RID: 22105
		private string spouseNameField;

		// Token: 0x0400565A RID: 22106
		private string surnameField;

		// Token: 0x0400565B RID: 22107
		private DateTime weddingAnniversaryField;

		// Token: 0x0400565C RID: 22108
		private bool weddingAnniversaryFieldSpecified;
	}
}
