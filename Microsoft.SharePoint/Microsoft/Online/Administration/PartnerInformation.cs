using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005D0 RID: 1488
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "PartnerInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class PartnerInformation : IExtensibleDataObject
	{
		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06003685 RID: 13957 RVA: 0x001F90CB File Offset: 0x001F72CB
		// (set) Token: 0x06003686 RID: 13958 RVA: 0x001F90D3 File Offset: 0x001F72D3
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

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06003687 RID: 13959 RVA: 0x001F90DC File Offset: 0x001F72DC
		// (set) Token: 0x06003688 RID: 13960 RVA: 0x001F90E4 File Offset: 0x001F72E4
		[DataMember]
		public CompanyType? CompanyType
		{
			get
			{
				return this.CompanyTypeField;
			}
			set
			{
				this.CompanyTypeField = value;
			}
		}

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06003689 RID: 13961 RVA: 0x001F90ED File Offset: 0x001F72ED
		// (set) Token: 0x0600368A RID: 13962 RVA: 0x001F90F5 File Offset: 0x001F72F5
		[DataMember]
		public Guid[] Contracts
		{
			get
			{
				return this.ContractsField;
			}
			set
			{
				this.ContractsField = value;
			}
		}

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x0600368B RID: 13963 RVA: 0x001F90FE File Offset: 0x001F72FE
		// (set) Token: 0x0600368C RID: 13964 RVA: 0x001F9106 File Offset: 0x001F7306
		[DataMember]
		public bool? DapEnabled
		{
			get
			{
				return this.DapEnabledField;
			}
			set
			{
				this.DapEnabledField = value;
			}
		}

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x0600368D RID: 13965 RVA: 0x001F910F File Offset: 0x001F730F
		// (set) Token: 0x0600368E RID: 13966 RVA: 0x001F9117 File Offset: 0x001F7317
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

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x0600368F RID: 13967 RVA: 0x001F9120 File Offset: 0x001F7320
		// (set) Token: 0x06003690 RID: 13968 RVA: 0x001F9128 File Offset: 0x001F7328
		[DataMember]
		public string PartnerCommerceUrl
		{
			get
			{
				return this.PartnerCommerceUrlField;
			}
			set
			{
				this.PartnerCommerceUrlField = value;
			}
		}

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x06003691 RID: 13969 RVA: 0x001F9131 File Offset: 0x001F7331
		// (set) Token: 0x06003692 RID: 13970 RVA: 0x001F9139 File Offset: 0x001F7339
		[DataMember]
		public string PartnerCompanyName
		{
			get
			{
				return this.PartnerCompanyNameField;
			}
			set
			{
				this.PartnerCompanyNameField = value;
			}
		}

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06003693 RID: 13971 RVA: 0x001F9142 File Offset: 0x001F7342
		// (set) Token: 0x06003694 RID: 13972 RVA: 0x001F914A File Offset: 0x001F734A
		[DataMember]
		public PartnerContract[] PartnerContracts
		{
			get
			{
				return this.PartnerContractsField;
			}
			set
			{
				this.PartnerContractsField = value;
			}
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06003695 RID: 13973 RVA: 0x001F9153 File Offset: 0x001F7353
		// (set) Token: 0x06003696 RID: 13974 RVA: 0x001F915B File Offset: 0x001F735B
		[DataMember]
		public string PartnerHelpUrl
		{
			get
			{
				return this.PartnerHelpUrlField;
			}
			set
			{
				this.PartnerHelpUrlField = value;
			}
		}

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06003697 RID: 13975 RVA: 0x001F9164 File Offset: 0x001F7364
		// (set) Token: 0x06003698 RID: 13976 RVA: 0x001F916C File Offset: 0x001F736C
		[DataMember]
		public string[] PartnerSupportEmails
		{
			get
			{
				return this.PartnerSupportEmailsField;
			}
			set
			{
				this.PartnerSupportEmailsField = value;
			}
		}

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06003699 RID: 13977 RVA: 0x001F9175 File Offset: 0x001F7375
		// (set) Token: 0x0600369A RID: 13978 RVA: 0x001F917D File Offset: 0x001F737D
		[DataMember]
		public string[] PartnerSupportTelephones
		{
			get
			{
				return this.PartnerSupportTelephonesField;
			}
			set
			{
				this.PartnerSupportTelephonesField = value;
			}
		}

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x0600369B RID: 13979 RVA: 0x001F9186 File Offset: 0x001F7386
		// (set) Token: 0x0600369C RID: 13980 RVA: 0x001F918E File Offset: 0x001F738E
		[DataMember]
		public string PartnerSupportUrl
		{
			get
			{
				return this.PartnerSupportUrlField;
			}
			set
			{
				this.PartnerSupportUrlField = value;
			}
		}

		// Token: 0x0400256A RID: 9578
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400256B RID: 9579
		private CompanyType? CompanyTypeField;

		// Token: 0x0400256C RID: 9580
		private Guid[] ContractsField;

		// Token: 0x0400256D RID: 9581
		private bool? DapEnabledField;

		// Token: 0x0400256E RID: 9582
		private Guid? ObjectIdField;

		// Token: 0x0400256F RID: 9583
		private string PartnerCommerceUrlField;

		// Token: 0x04002570 RID: 9584
		private string PartnerCompanyNameField;

		// Token: 0x04002571 RID: 9585
		private PartnerContract[] PartnerContractsField;

		// Token: 0x04002572 RID: 9586
		private string PartnerHelpUrlField;

		// Token: 0x04002573 RID: 9587
		private string[] PartnerSupportEmailsField;

		// Token: 0x04002574 RID: 9588
		private string[] PartnerSupportTelephonesField;

		// Token: 0x04002575 RID: 9589
		private string PartnerSupportUrlField;
	}
}
