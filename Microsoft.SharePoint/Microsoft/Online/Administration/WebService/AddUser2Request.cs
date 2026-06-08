using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000407 RID: 1031
	[DataContract(Name = "AddUser2Request", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddUser2Request : Request
	{
		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06002EF3 RID: 12019 RVA: 0x001F514A File Offset: 0x001F334A
		// (set) Token: 0x06002EF4 RID: 12020 RVA: 0x001F5152 File Offset: 0x001F3352
		[DataMember]
		public bool? ForceChangePassword
		{
			get
			{
				return this.ForceChangePasswordField;
			}
			set
			{
				this.ForceChangePasswordField = value;
			}
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06002EF5 RID: 12021 RVA: 0x001F515B File Offset: 0x001F335B
		// (set) Token: 0x06002EF6 RID: 12022 RVA: 0x001F5163 File Offset: 0x001F3363
		[DataMember]
		public AccountSkuIdentifier[] LicenseAssignment
		{
			get
			{
				return this.LicenseAssignmentField;
			}
			set
			{
				this.LicenseAssignmentField = value;
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06002EF7 RID: 12023 RVA: 0x001F516C File Offset: 0x001F336C
		// (set) Token: 0x06002EF8 RID: 12024 RVA: 0x001F5174 File Offset: 0x001F3374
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

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06002EF9 RID: 12025 RVA: 0x001F517D File Offset: 0x001F337D
		// (set) Token: 0x06002EFA RID: 12026 RVA: 0x001F5185 File Offset: 0x001F3385
		[DataMember]
		public string Password
		{
			get
			{
				return this.PasswordField;
			}
			set
			{
				this.PasswordField = value;
			}
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06002EFB RID: 12027 RVA: 0x001F518E File Offset: 0x001F338E
		// (set) Token: 0x06002EFC RID: 12028 RVA: 0x001F5196 File Offset: 0x001F3396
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

		// Token: 0x0400216E RID: 8558
		private bool? ForceChangePasswordField;

		// Token: 0x0400216F RID: 8559
		private AccountSkuIdentifier[] LicenseAssignmentField;

		// Token: 0x04002170 RID: 8560
		private LicenseOption[] LicenseOptionsField;

		// Token: 0x04002171 RID: 8561
		private string PasswordField;

		// Token: 0x04002172 RID: 8562
		private User UserField;
	}
}
