using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004C9 RID: 1225
	[DataContract(Name = "LoginUserResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class LoginUserResponse : Response
	{
		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x06003207 RID: 12807 RVA: 0x001F6B13 File Offset: 0x001F4D13
		// (set) Token: 0x06003208 RID: 12808 RVA: 0x001F6B1B File Offset: 0x001F4D1B
		[DataMember]
		public AccountSkuDetails[] AccountSkus
		{
			get
			{
				return this.AccountSkusField;
			}
			set
			{
				this.AccountSkusField = value;
			}
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06003209 RID: 12809 RVA: 0x001F6B24 File Offset: 0x001F4D24
		// (set) Token: 0x0600320A RID: 12810 RVA: 0x001F6B2C File Offset: 0x001F4D2C
		[DataMember]
		public CompanyInformation CompanyInformation
		{
			get
			{
				return this.CompanyInformationField;
			}
			set
			{
				this.CompanyInformationField = value;
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x0600320B RID: 12811 RVA: 0x001F6B35 File Offset: 0x001F4D35
		// (set) Token: 0x0600320C RID: 12812 RVA: 0x001F6B3D File Offset: 0x001F4D3D
		[DataMember]
		public Domain[] Domains
		{
			get
			{
				return this.DomainsField;
			}
			set
			{
				this.DomainsField = value;
			}
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x0600320D RID: 12813 RVA: 0x001F6B46 File Offset: 0x001F4D46
		// (set) Token: 0x0600320E RID: 12814 RVA: 0x001F6B4E File Offset: 0x001F4D4E
		[DataMember]
		public MsolTask[] Tasks
		{
			get
			{
				return this.TasksField;
			}
			set
			{
				this.TasksField = value;
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x0600320F RID: 12815 RVA: 0x001F6B57 File Offset: 0x001F4D57
		// (set) Token: 0x06003210 RID: 12816 RVA: 0x001F6B5F File Offset: 0x001F4D5F
		[DataMember]
		public User User
		{
			get
			{
				return this.UserField;
			}
			set
			{
				this.UserField = value;
			}
		}

		// Token: 0x04002297 RID: 8855
		private AccountSkuDetails[] AccountSkusField;

		// Token: 0x04002298 RID: 8856
		private CompanyInformation CompanyInformationField;

		// Token: 0x04002299 RID: 8857
		private Domain[] DomainsField;

		// Token: 0x0400229A RID: 8858
		private MsolTask[] TasksField;

		// Token: 0x0400229B RID: 8859
		private User UserField;
	}
}
