using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005A6 RID: 1446
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "Group", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class Group : IExtensibleDataObject
	{
		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x060034BD RID: 13501 RVA: 0x001F81B5 File Offset: 0x001F63B5
		// (set) Token: 0x060034BE RID: 13502 RVA: 0x001F81BD File Offset: 0x001F63BD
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

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x060034BF RID: 13503 RVA: 0x001F81C6 File Offset: 0x001F63C6
		// (set) Token: 0x060034C0 RID: 13504 RVA: 0x001F81CE File Offset: 0x001F63CE
		[DataMember]
		public string CommonName
		{
			get
			{
				return this.CommonNameField;
			}
			set
			{
				this.CommonNameField = value;
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x060034C1 RID: 13505 RVA: 0x001F81D7 File Offset: 0x001F63D7
		// (set) Token: 0x060034C2 RID: 13506 RVA: 0x001F81DF File Offset: 0x001F63DF
		[DataMember]
		public string Description
		{
			get
			{
				return this.DescriptionField;
			}
			set
			{
				this.DescriptionField = value;
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x060034C3 RID: 13507 RVA: 0x001F81E8 File Offset: 0x001F63E8
		// (set) Token: 0x060034C4 RID: 13508 RVA: 0x001F81F0 File Offset: 0x001F63F0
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

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x060034C5 RID: 13509 RVA: 0x001F81F9 File Offset: 0x001F63F9
		// (set) Token: 0x060034C6 RID: 13510 RVA: 0x001F8201 File Offset: 0x001F6401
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

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x060034C7 RID: 13511 RVA: 0x001F820A File Offset: 0x001F640A
		// (set) Token: 0x060034C8 RID: 13512 RVA: 0x001F8212 File Offset: 0x001F6412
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

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x060034C9 RID: 13513 RVA: 0x001F821B File Offset: 0x001F641B
		// (set) Token: 0x060034CA RID: 13514 RVA: 0x001F8223 File Offset: 0x001F6423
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

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x060034CB RID: 13515 RVA: 0x001F822C File Offset: 0x001F642C
		// (set) Token: 0x060034CC RID: 13516 RVA: 0x001F8234 File Offset: 0x001F6434
		[DataMember]
		public GroupType? GroupType
		{
			get
			{
				return this.GroupTypeField;
			}
			set
			{
				this.GroupTypeField = value;
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x060034CD RID: 13517 RVA: 0x001F823D File Offset: 0x001F643D
		// (set) Token: 0x060034CE RID: 13518 RVA: 0x001F8245 File Offset: 0x001F6445
		[DataMember]
		public bool? IsSystem
		{
			get
			{
				return this.IsSystemField;
			}
			set
			{
				this.IsSystemField = value;
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x060034CF RID: 13519 RVA: 0x001F824E File Offset: 0x001F644E
		// (set) Token: 0x060034D0 RID: 13520 RVA: 0x001F8256 File Offset: 0x001F6456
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

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x060034D1 RID: 13521 RVA: 0x001F825F File Offset: 0x001F645F
		// (set) Token: 0x060034D2 RID: 13522 RVA: 0x001F8267 File Offset: 0x001F6467
		[DataMember]
		public AccountSkuIdentifier[] Licenses
		{
			get
			{
				return this.LicensesField;
			}
			set
			{
				this.LicensesField = value;
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x060034D3 RID: 13523 RVA: 0x001F8270 File Offset: 0x001F6470
		// (set) Token: 0x060034D4 RID: 13524 RVA: 0x001F8278 File Offset: 0x001F6478
		[DataMember]
		public string ManagedBy
		{
			get
			{
				return this.ManagedByField;
			}
			set
			{
				this.ManagedByField = value;
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x060034D5 RID: 13525 RVA: 0x001F8281 File Offset: 0x001F6481
		// (set) Token: 0x060034D6 RID: 13526 RVA: 0x001F8289 File Offset: 0x001F6489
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

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x060034D7 RID: 13527 RVA: 0x001F8292 File Offset: 0x001F6492
		// (set) Token: 0x060034D8 RID: 13528 RVA: 0x001F829A File Offset: 0x001F649A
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

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x060034D9 RID: 13529 RVA: 0x001F82A3 File Offset: 0x001F64A3
		// (set) Token: 0x060034DA RID: 13530 RVA: 0x001F82AB File Offset: 0x001F64AB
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

		// Token: 0x040023D3 RID: 9171
		private ExtensionDataObject extensionDataField;

		// Token: 0x040023D4 RID: 9172
		private string CommonNameField;

		// Token: 0x040023D5 RID: 9173
		private string DescriptionField;

		// Token: 0x040023D6 RID: 9174
		private DirSyncProvisioningError[] DirSyncProvisioningErrorsField;

		// Token: 0x040023D7 RID: 9175
		private string DisplayNameField;

		// Token: 0x040023D8 RID: 9176
		private string EmailAddressField;

		// Token: 0x040023D9 RID: 9177
		private ValidationError[] ErrorsField;

		// Token: 0x040023DA RID: 9178
		private GroupType? GroupTypeField;

		// Token: 0x040023DB RID: 9179
		private bool? IsSystemField;

		// Token: 0x040023DC RID: 9180
		private DateTime? LastDirSyncTimeField;

		// Token: 0x040023DD RID: 9181
		private AccountSkuIdentifier[] LicensesField;

		// Token: 0x040023DE RID: 9182
		private string ManagedByField;

		// Token: 0x040023DF RID: 9183
		private Guid? ObjectIdField;

		// Token: 0x040023E0 RID: 9184
		private string[] ProxyAddressesField;

		// Token: 0x040023E1 RID: 9185
		private ValidationStatus? ValidationStatusField;
	}
}
