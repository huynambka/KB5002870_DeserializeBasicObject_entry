using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005A5 RID: 1445
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "Key", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class Key : IExtensibleDataObject
	{
		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x060034AA RID: 13482 RVA: 0x001F8114 File Offset: 0x001F6314
		// (set) Token: 0x060034AB RID: 13483 RVA: 0x001F811C File Offset: 0x001F631C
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

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x060034AC RID: 13484 RVA: 0x001F8125 File Offset: 0x001F6325
		// (set) Token: 0x060034AD RID: 13485 RVA: 0x001F812D File Offset: 0x001F632D
		[DataMember]
		public byte[] ApplicationKeyIdentifier
		{
			get
			{
				return this.ApplicationKeyIdentifierField;
			}
			set
			{
				this.ApplicationKeyIdentifierField = value;
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x060034AE RID: 13486 RVA: 0x001F8136 File Offset: 0x001F6336
		// (set) Token: 0x060034AF RID: 13487 RVA: 0x001F813E File Offset: 0x001F633E
		[DataMember]
		public byte[] CryptographicKeyValue
		{
			get
			{
				return this.CryptographicKeyValueField;
			}
			set
			{
				this.CryptographicKeyValueField = value;
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x060034B0 RID: 13488 RVA: 0x001F8147 File Offset: 0x001F6347
		// (set) Token: 0x060034B1 RID: 13489 RVA: 0x001F814F File Offset: 0x001F634F
		[DataMember]
		public DateTime? EndDate
		{
			get
			{
				return this.EndDateField;
			}
			set
			{
				this.EndDateField = value;
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x060034B2 RID: 13490 RVA: 0x001F8158 File Offset: 0x001F6358
		// (set) Token: 0x060034B3 RID: 13491 RVA: 0x001F8160 File Offset: 0x001F6360
		[DataMember]
		public Guid KeyId
		{
			get
			{
				return this.KeyIdField;
			}
			set
			{
				this.KeyIdField = value;
			}
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x060034B4 RID: 13492 RVA: 0x001F8169 File Offset: 0x001F6369
		// (set) Token: 0x060034B5 RID: 13493 RVA: 0x001F8171 File Offset: 0x001F6371
		[DataMember]
		public string KeyType
		{
			get
			{
				return this.KeyTypeField;
			}
			set
			{
				this.KeyTypeField = value;
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x060034B6 RID: 13494 RVA: 0x001F817A File Offset: 0x001F637A
		// (set) Token: 0x060034B7 RID: 13495 RVA: 0x001F8182 File Offset: 0x001F6382
		[DataMember]
		public string PasswordKeyValue
		{
			get
			{
				return this.PasswordKeyValueField;
			}
			set
			{
				this.PasswordKeyValueField = value;
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x060034B8 RID: 13496 RVA: 0x001F818B File Offset: 0x001F638B
		// (set) Token: 0x060034B9 RID: 13497 RVA: 0x001F8193 File Offset: 0x001F6393
		[DataMember]
		public DateTime? StartDate
		{
			get
			{
				return this.StartDateField;
			}
			set
			{
				this.StartDateField = value;
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x060034BA RID: 13498 RVA: 0x001F819C File Offset: 0x001F639C
		// (set) Token: 0x060034BB RID: 13499 RVA: 0x001F81A4 File Offset: 0x001F63A4
		[DataMember]
		public string Usage
		{
			get
			{
				return this.UsageField;
			}
			set
			{
				this.UsageField = value;
			}
		}

		// Token: 0x040023CA RID: 9162
		private ExtensionDataObject extensionDataField;

		// Token: 0x040023CB RID: 9163
		private byte[] ApplicationKeyIdentifierField;

		// Token: 0x040023CC RID: 9164
		private byte[] CryptographicKeyValueField;

		// Token: 0x040023CD RID: 9165
		private DateTime? EndDateField;

		// Token: 0x040023CE RID: 9166
		private Guid KeyIdField;

		// Token: 0x040023CF RID: 9167
		private string KeyTypeField;

		// Token: 0x040023D0 RID: 9168
		private string PasswordKeyValueField;

		// Token: 0x040023D1 RID: 9169
		private DateTime? StartDateField;

		// Token: 0x040023D2 RID: 9170
		private string UsageField;
	}
}
