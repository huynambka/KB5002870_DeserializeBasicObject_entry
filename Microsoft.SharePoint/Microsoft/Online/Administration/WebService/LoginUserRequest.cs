using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000432 RID: 1074
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "LoginUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class LoginUserRequest : Request
	{
		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06002FD8 RID: 12248 RVA: 0x001F58CF File Offset: 0x001F3ACF
		// (set) Token: 0x06002FD9 RID: 12249 RVA: 0x001F58D7 File Offset: 0x001F3AD7
		[DataMember]
		public Guid? AccountId
		{
			get
			{
				return this.AccountIdField;
			}
			set
			{
				this.AccountIdField = value;
			}
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06002FDA RID: 12250 RVA: 0x001F58E0 File Offset: 0x001F3AE0
		// (set) Token: 0x06002FDB RID: 12251 RVA: 0x001F58E8 File Offset: 0x001F3AE8
		[DataMember]
		public DomainSearchFilter SearchFilter
		{
			get
			{
				return this.SearchFilterField;
			}
			set
			{
				this.SearchFilterField = value;
			}
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06002FDC RID: 12252 RVA: 0x001F58F1 File Offset: 0x001F3AF1
		// (set) Token: 0x06002FDD RID: 12253 RVA: 0x001F58F9 File Offset: 0x001F3AF9
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x040021CB RID: 8651
		private Guid? AccountIdField;

		// Token: 0x040021CC RID: 8652
		private DomainSearchFilter SearchFilterField;

		// Token: 0x040021CD RID: 8653
		private string UserPrincipalNameField;
	}
}
