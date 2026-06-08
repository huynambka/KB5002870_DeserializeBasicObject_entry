using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000406 RID: 1030
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class AddUserRequest : Request
	{
		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x06002EE8 RID: 12008 RVA: 0x001F50ED File Offset: 0x001F32ED
		// (set) Token: 0x06002EE9 RID: 12009 RVA: 0x001F50F5 File Offset: 0x001F32F5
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

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06002EEA RID: 12010 RVA: 0x001F50FE File Offset: 0x001F32FE
		// (set) Token: 0x06002EEB RID: 12011 RVA: 0x001F5106 File Offset: 0x001F3306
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

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x06002EEC RID: 12012 RVA: 0x001F510F File Offset: 0x001F330F
		// (set) Token: 0x06002EED RID: 12013 RVA: 0x001F5117 File Offset: 0x001F3317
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

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06002EEE RID: 12014 RVA: 0x001F5120 File Offset: 0x001F3320
		// (set) Token: 0x06002EEF RID: 12015 RVA: 0x001F5128 File Offset: 0x001F3328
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

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06002EF0 RID: 12016 RVA: 0x001F5131 File Offset: 0x001F3331
		// (set) Token: 0x06002EF1 RID: 12017 RVA: 0x001F5139 File Offset: 0x001F3339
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

		// Token: 0x04002169 RID: 8553
		private bool? ForceChangePasswordField;

		// Token: 0x0400216A RID: 8554
		private AccountSkuIdentifier[] LicenseAssignmentField;

		// Token: 0x0400216B RID: 8555
		private LicenseOption[] LicenseOptionsField;

		// Token: 0x0400216C RID: 8556
		private string PasswordField;

		// Token: 0x0400216D RID: 8557
		private User UserField;
	}
}
