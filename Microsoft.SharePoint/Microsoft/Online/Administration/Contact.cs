using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005F3 RID: 1523
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "Contact", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class Contact : IExtensibleDataObject
	{
		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06003798 RID: 14232 RVA: 0x001F99DE File Offset: 0x001F7BDE
		// (set) Token: 0x06003799 RID: 14233 RVA: 0x001F99E6 File Offset: 0x001F7BE6
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x0600379A RID: 14234 RVA: 0x001F99EF File Offset: 0x001F7BEF
		// (set) Token: 0x0600379B RID: 14235 RVA: 0x001F99F7 File Offset: 0x001F7BF7
		[DataMember]
		public string City
		{
			get
			{
				return this.CityField;
			}
			set
			{
				this.CityField = value;
			}
		}

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x0600379C RID: 14236 RVA: 0x001F9A00 File Offset: 0x001F7C00
		// (set) Token: 0x0600379D RID: 14237 RVA: 0x001F9A08 File Offset: 0x001F7C08
		[DataMember]
		public string CompanyName
		{
			get
			{
				return this.CompanyNameField;
			}
			set
			{
				this.CompanyNameField = value;
			}
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x0600379E RID: 14238 RVA: 0x001F9A11 File Offset: 0x001F7C11
		// (set) Token: 0x0600379F RID: 14239 RVA: 0x001F9A19 File Offset: 0x001F7C19
		[DataMember]
		public string Country
		{
			get
			{
				return this.CountryField;
			}
			set
			{
				this.CountryField = value;
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x060037A0 RID: 14240 RVA: 0x001F9A22 File Offset: 0x001F7C22
		// (set) Token: 0x060037A1 RID: 14241 RVA: 0x001F9A2A File Offset: 0x001F7C2A
		[DataMember]
		public string Department
		{
			get
			{
				return this.DepartmentField;
			}
			set
			{
				this.DepartmentField = value;
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x060037A2 RID: 14242 RVA: 0x001F9A33 File Offset: 0x001F7C33
		// (set) Token: 0x060037A3 RID: 14243 RVA: 0x001F9A3B File Offset: 0x001F7C3B
		[DataMember]
		public DirSyncProvisioningError[] DirSyncProvisioningErrors
		{
			get
			{
				return this.DirSyncProvisioningErrorsField;
			}
			set
			{
				this.DirSyncProvisioningErrorsField = value;
			}
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x060037A4 RID: 14244 RVA: 0x001F9A44 File Offset: 0x001F7C44
		// (set) Token: 0x060037A5 RID: 14245 RVA: 0x001F9A4C File Offset: 0x001F7C4C
		[DataMember]
		public string DisplayName
		{
			get
			{
				return this.DisplayNameField;
			}
			set
			{
				this.DisplayNameField = value;
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x060037A6 RID: 14246 RVA: 0x001F9A55 File Offset: 0x001F7C55
		// (set) Token: 0x060037A7 RID: 14247 RVA: 0x001F9A5D File Offset: 0x001F7C5D
		[DataMember]
		public string EmailAddress
		{
			get
			{
				return this.EmailAddressField;
			}
			set
			{
				this.EmailAddressField = value;
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x060037A8 RID: 14248 RVA: 0x001F9A66 File Offset: 0x001F7C66
		// (set) Token: 0x060037A9 RID: 14249 RVA: 0x001F9A6E File Offset: 0x001F7C6E
		[DataMember]
		public ValidationError[] Errors
		{
			get
			{
				return this.ErrorsField;
			}
			set
			{
				this.ErrorsField = value;
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x060037AA RID: 14250 RVA: 0x001F9A77 File Offset: 0x001F7C77
		// (set) Token: 0x060037AB RID: 14251 RVA: 0x001F9A7F File Offset: 0x001F7C7F
		[DataMember]
		public string Fax
		{
			get
			{
				return this.FaxField;
			}
			set
			{
				this.FaxField = value;
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x060037AC RID: 14252 RVA: 0x001F9A88 File Offset: 0x001F7C88
		// (set) Token: 0x060037AD RID: 14253 RVA: 0x001F9A90 File Offset: 0x001F7C90
		[DataMember]
		public string FirstName
		{
			get
			{
				return this.FirstNameField;
			}
			set
			{
				this.FirstNameField = value;
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x060037AE RID: 14254 RVA: 0x001F9A99 File Offset: 0x001F7C99
		// (set) Token: 0x060037AF RID: 14255 RVA: 0x001F9AA1 File Offset: 0x001F7CA1
		[DataMember]
		public DateTime? LastDirSyncTime
		{
			get
			{
				return this.LastDirSyncTimeField;
			}
			set
			{
				this.LastDirSyncTimeField = value;
			}
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x060037B0 RID: 14256 RVA: 0x001F9AAA File Offset: 0x001F7CAA
		// (set) Token: 0x060037B1 RID: 14257 RVA: 0x001F9AB2 File Offset: 0x001F7CB2
		[DataMember]
		public string LastName
		{
			get
			{
				return this.LastNameField;
			}
			set
			{
				this.LastNameField = value;
			}
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x060037B2 RID: 14258 RVA: 0x001F9ABB File Offset: 0x001F7CBB
		// (set) Token: 0x060037B3 RID: 14259 RVA: 0x001F9AC3 File Offset: 0x001F7CC3
		[DataMember]
		public string MobilePhone
		{
			get
			{
				return this.MobilePhoneField;
			}
			set
			{
				this.MobilePhoneField = value;
			}
		}

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x060037B4 RID: 14260 RVA: 0x001F9ACC File Offset: 0x001F7CCC
		// (set) Token: 0x060037B5 RID: 14261 RVA: 0x001F9AD4 File Offset: 0x001F7CD4
		[DataMember]
		public Guid? ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x060037B6 RID: 14262 RVA: 0x001F9ADD File Offset: 0x001F7CDD
		// (set) Token: 0x060037B7 RID: 14263 RVA: 0x001F9AE5 File Offset: 0x001F7CE5
		[DataMember]
		public string Office
		{
			get
			{
				return this.OfficeField;
			}
			set
			{
				this.OfficeField = value;
			}
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x060037B8 RID: 14264 RVA: 0x001F9AEE File Offset: 0x001F7CEE
		// (set) Token: 0x060037B9 RID: 14265 RVA: 0x001F9AF6 File Offset: 0x001F7CF6
		[DataMember]
		public string PhoneNumber
		{
			get
			{
				return this.PhoneNumberField;
			}
			set
			{
				this.PhoneNumberField = value;
			}
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x060037BA RID: 14266 RVA: 0x001F9AFF File Offset: 0x001F7CFF
		// (set) Token: 0x060037BB RID: 14267 RVA: 0x001F9B07 File Offset: 0x001F7D07
		[DataMember]
		public string PostalCode
		{
			get
			{
				return this.PostalCodeField;
			}
			set
			{
				this.PostalCodeField = value;
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x060037BC RID: 14268 RVA: 0x001F9B10 File Offset: 0x001F7D10
		// (set) Token: 0x060037BD RID: 14269 RVA: 0x001F9B18 File Offset: 0x001F7D18
		[DataMember]
		public string[] ProxyAddresses
		{
			get
			{
				return this.ProxyAddressesField;
			}
			set
			{
				this.ProxyAddressesField = value;
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x060037BE RID: 14270 RVA: 0x001F9B21 File Offset: 0x001F7D21
		// (set) Token: 0x060037BF RID: 14271 RVA: 0x001F9B29 File Offset: 0x001F7D29
		[DataMember]
		public string State
		{
			get
			{
				return this.StateField;
			}
			set
			{
				this.StateField = value;
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x060037C0 RID: 14272 RVA: 0x001F9B32 File Offset: 0x001F7D32
		// (set) Token: 0x060037C1 RID: 14273 RVA: 0x001F9B3A File Offset: 0x001F7D3A
		[DataMember]
		public string StreetAddress
		{
			get
			{
				return this.StreetAddressField;
			}
			set
			{
				this.StreetAddressField = value;
			}
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x060037C2 RID: 14274 RVA: 0x001F9B43 File Offset: 0x001F7D43
		// (set) Token: 0x060037C3 RID: 14275 RVA: 0x001F9B4B File Offset: 0x001F7D4B
		[DataMember]
		public string Title
		{
			get
			{
				return this.TitleField;
			}
			set
			{
				this.TitleField = value;
			}
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x060037C4 RID: 14276 RVA: 0x001F9B54 File Offset: 0x001F7D54
		// (set) Token: 0x060037C5 RID: 14277 RVA: 0x001F9B5C File Offset: 0x001F7D5C
		[DataMember]
		public ValidationStatus? ValidationStatus
		{
			get
			{
				return this.ValidationStatusField;
			}
			set
			{
				this.ValidationStatusField = value;
			}
		}

		// Token: 0x040025FD RID: 9725
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025FE RID: 9726
		private string CityField;

		// Token: 0x040025FF RID: 9727
		private string CompanyNameField;

		// Token: 0x04002600 RID: 9728
		private string CountryField;

		// Token: 0x04002601 RID: 9729
		private string DepartmentField;

		// Token: 0x04002602 RID: 9730
		private DirSyncProvisioningError[] DirSyncProvisioningErrorsField;

		// Token: 0x04002603 RID: 9731
		private string DisplayNameField;

		// Token: 0x04002604 RID: 9732
		private string EmailAddressField;

		// Token: 0x04002605 RID: 9733
		private ValidationError[] ErrorsField;

		// Token: 0x04002606 RID: 9734
		private string FaxField;

		// Token: 0x04002607 RID: 9735
		private string FirstNameField;

		// Token: 0x04002608 RID: 9736
		private DateTime? LastDirSyncTimeField;

		// Token: 0x04002609 RID: 9737
		private string LastNameField;

		// Token: 0x0400260A RID: 9738
		private string MobilePhoneField;

		// Token: 0x0400260B RID: 9739
		private Guid? ObjectIdField;

		// Token: 0x0400260C RID: 9740
		private string OfficeField;

		// Token: 0x0400260D RID: 9741
		private string PhoneNumberField;

		// Token: 0x0400260E RID: 9742
		private string PostalCodeField;

		// Token: 0x0400260F RID: 9743
		private string[] ProxyAddressesField;

		// Token: 0x04002610 RID: 9744
		private string StateField;

		// Token: 0x04002611 RID: 9745
		private string StreetAddressField;

		// Token: 0x04002612 RID: 9746
		private string TitleField;

		// Token: 0x04002613 RID: 9747
		private ValidationStatus? ValidationStatusField;
	}
}
