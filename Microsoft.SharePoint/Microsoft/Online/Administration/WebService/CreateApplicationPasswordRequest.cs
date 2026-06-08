using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000431 RID: 1073
	[DataContract(Name = "CreateApplicationPasswordRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class CreateApplicationPasswordRequest : Request
	{
		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06002FD3 RID: 12243 RVA: 0x001F58A5 File Offset: 0x001F3AA5
		// (set) Token: 0x06002FD4 RID: 12244 RVA: 0x001F58AD File Offset: 0x001F3AAD
		[DataMember]
		public string PasswordName
		{
			get
			{
				return this.PasswordNameField;
			}
			set
			{
				this.PasswordNameField = value;
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06002FD5 RID: 12245 RVA: 0x001F58B6 File Offset: 0x001F3AB6
		// (set) Token: 0x06002FD6 RID: 12246 RVA: 0x001F58BE File Offset: 0x001F3ABE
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

		// Token: 0x040021C9 RID: 8649
		private string PasswordNameField;

		// Token: 0x040021CA RID: 8650
		private string UserPrincipalNameField;
	}
}
