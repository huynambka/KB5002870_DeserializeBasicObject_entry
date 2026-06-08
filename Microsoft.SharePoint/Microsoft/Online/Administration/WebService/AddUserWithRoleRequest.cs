using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000434 RID: 1076
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddUserWithRoleRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class AddUserWithRoleRequest : Request
	{
		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x001F5934 File Offset: 0x001F3B34
		// (set) Token: 0x06002FE5 RID: 12261 RVA: 0x001F593C File Offset: 0x001F3B3C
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

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x001F5945 File Offset: 0x001F3B45
		// (set) Token: 0x06002FE7 RID: 12263 RVA: 0x001F594D File Offset: 0x001F3B4D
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

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06002FE8 RID: 12264 RVA: 0x001F5956 File Offset: 0x001F3B56
		// (set) Token: 0x06002FE9 RID: 12265 RVA: 0x001F595E File Offset: 0x001F3B5E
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

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06002FEA RID: 12266 RVA: 0x001F5967 File Offset: 0x001F3B67
		// (set) Token: 0x06002FEB RID: 12267 RVA: 0x001F596F File Offset: 0x001F3B6F
		[DataMember]
		public Guid RoleObjectId
		{
			get
			{
				return this.RoleObjectIdField;
			}
			set
			{
				this.RoleObjectIdField = value;
			}
		}

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06002FEC RID: 12268 RVA: 0x001F5978 File Offset: 0x001F3B78
		// (set) Token: 0x06002FED RID: 12269 RVA: 0x001F5980 File Offset: 0x001F3B80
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

		// Token: 0x040021D0 RID: 8656
		private AccountSkuIdentifier[] LicenseAssignmentField;

		// Token: 0x040021D1 RID: 8657
		private LicenseOption[] LicenseOptionsField;

		// Token: 0x040021D2 RID: 8658
		private string PasswordField;

		// Token: 0x040021D3 RID: 8659
		private Guid RoleObjectIdField;

		// Token: 0x040021D4 RID: 8660
		private User UserField;
	}
}
