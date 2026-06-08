using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000413 RID: 1043
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ActivateUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ActivateUserRequest : Request
	{
		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06002F45 RID: 12101 RVA: 0x001F53FD File Offset: 0x001F35FD
		// (set) Token: 0x06002F46 RID: 12102 RVA: 0x001F5405 File Offset: 0x001F3605
		[DataMember]
		public AccountSkuIdentifier[] AddLicenses
		{
			get
			{
				return this.AddLicensesField;
			}
			set
			{
				this.AddLicensesField = value;
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06002F47 RID: 12103 RVA: 0x001F540E File Offset: 0x001F360E
		// (set) Token: 0x06002F48 RID: 12104 RVA: 0x001F5416 File Offset: 0x001F3616
		[DataMember]
		public bool? IsPasswordResetRequired
		{
			get
			{
				return this.IsPasswordResetRequiredField;
			}
			set
			{
				this.IsPasswordResetRequiredField = value;
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06002F49 RID: 12105 RVA: 0x001F541F File Offset: 0x001F361F
		// (set) Token: 0x06002F4A RID: 12106 RVA: 0x001F5427 File Offset: 0x001F3627
		[DataMember]
		public LicenseOption[] LicenseOptions
		{
			get
			{
				return this.LicenseOptionsField;
			}
			set
			{
				this.LicenseOptionsField = value;
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06002F4B RID: 12107 RVA: 0x001F5430 File Offset: 0x001F3630
		// (set) Token: 0x06002F4C RID: 12108 RVA: 0x001F5438 File Offset: 0x001F3638
		[DataMember]
		public string NewPassword
		{
			get
			{
				return this.NewPasswordField;
			}
			set
			{
				this.NewPasswordField = value;
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06002F4D RID: 12109 RVA: 0x001F5441 File Offset: 0x001F3641
		// (set) Token: 0x06002F4E RID: 12110 RVA: 0x001F5449 File Offset: 0x001F3649
		[DataMember]
		public AccountSkuIdentifier[] RemoveLicenses
		{
			get
			{
				return this.RemoveLicensesField;
			}
			set
			{
				this.RemoveLicensesField = value;
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06002F4F RID: 12111 RVA: 0x001F5452 File Offset: 0x001F3652
		// (set) Token: 0x06002F50 RID: 12112 RVA: 0x001F545A File Offset: 0x001F365A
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

		// Token: 0x04002191 RID: 8593
		private AccountSkuIdentifier[] AddLicensesField;

		// Token: 0x04002192 RID: 8594
		private bool? IsPasswordResetRequiredField;

		// Token: 0x04002193 RID: 8595
		private LicenseOption[] LicenseOptionsField;

		// Token: 0x04002194 RID: 8596
		private string NewPasswordField;

		// Token: 0x04002195 RID: 8597
		private AccountSkuIdentifier[] RemoveLicensesField;

		// Token: 0x04002196 RID: 8598
		private User UserField;
	}
}
