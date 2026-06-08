using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005AA RID: 1450
	[DebuggerStepThrough]
	[DataContract(Name = "GroupMember", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GroupMember : IExtensibleDataObject
	{
		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x060034F2 RID: 13554 RVA: 0x001F8376 File Offset: 0x001F6576
		// (set) Token: 0x060034F3 RID: 13555 RVA: 0x001F837E File Offset: 0x001F657E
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

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x060034F4 RID: 13556 RVA: 0x001F8387 File Offset: 0x001F6587
		// (set) Token: 0x060034F5 RID: 13557 RVA: 0x001F838F File Offset: 0x001F658F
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

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x060034F6 RID: 13558 RVA: 0x001F8398 File Offset: 0x001F6598
		// (set) Token: 0x060034F7 RID: 13559 RVA: 0x001F83A0 File Offset: 0x001F65A0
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

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x060034F8 RID: 13560 RVA: 0x001F83A9 File Offset: 0x001F65A9
		// (set) Token: 0x060034F9 RID: 13561 RVA: 0x001F83B1 File Offset: 0x001F65B1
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

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x060034FA RID: 13562 RVA: 0x001F83BA File Offset: 0x001F65BA
		// (set) Token: 0x060034FB RID: 13563 RVA: 0x001F83C2 File Offset: 0x001F65C2
		[DataMember]
		public GroupMemberType GroupMemberType
		{
			get
			{
				return this.GroupMemberTypeField;
			}
			set
			{
				this.GroupMemberTypeField = value;
			}
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x060034FC RID: 13564 RVA: 0x001F83CB File Offset: 0x001F65CB
		// (set) Token: 0x060034FD RID: 13565 RVA: 0x001F83D3 File Offset: 0x001F65D3
		[DataMember]
		public bool? IsLicensed
		{
			get
			{
				return this.IsLicensedField;
			}
			set
			{
				this.IsLicensedField = value;
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x060034FE RID: 13566 RVA: 0x001F83DC File Offset: 0x001F65DC
		// (set) Token: 0x060034FF RID: 13567 RVA: 0x001F83E4 File Offset: 0x001F65E4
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

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06003500 RID: 13568 RVA: 0x001F83ED File Offset: 0x001F65ED
		// (set) Token: 0x06003501 RID: 13569 RVA: 0x001F83F5 File Offset: 0x001F65F5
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

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06003502 RID: 13570 RVA: 0x001F83FE File Offset: 0x001F65FE
		// (set) Token: 0x06003503 RID: 13571 RVA: 0x001F8406 File Offset: 0x001F6606
		[DataMember]
		public ProvisioningStatus? OverallProvisioningStatus
		{
			get
			{
				return this.OverallProvisioningStatusField;
			}
			set
			{
				this.OverallProvisioningStatusField = value;
			}
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06003504 RID: 13572 RVA: 0x001F840F File Offset: 0x001F660F
		// (set) Token: 0x06003505 RID: 13573 RVA: 0x001F8417 File Offset: 0x001F6617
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

		// Token: 0x040023F0 RID: 9200
		private ExtensionDataObject extensionDataField;

		// Token: 0x040023F1 RID: 9201
		private string CommonNameField;

		// Token: 0x040023F2 RID: 9202
		private string DisplayNameField;

		// Token: 0x040023F3 RID: 9203
		private string EmailAddressField;

		// Token: 0x040023F4 RID: 9204
		private GroupMemberType GroupMemberTypeField;

		// Token: 0x040023F5 RID: 9205
		private bool? IsLicensedField;

		// Token: 0x040023F6 RID: 9206
		private DateTime? LastDirSyncTimeField;

		// Token: 0x040023F7 RID: 9207
		private Guid? ObjectIdField;

		// Token: 0x040023F8 RID: 9208
		private ProvisioningStatus? OverallProvisioningStatusField;

		// Token: 0x040023F9 RID: 9209
		private ValidationStatus? ValidationStatusField;
	}
}
