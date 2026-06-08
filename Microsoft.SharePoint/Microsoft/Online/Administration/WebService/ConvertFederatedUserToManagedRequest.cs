using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000421 RID: 1057
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ConvertFederatedUserToManagedRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ConvertFederatedUserToManagedRequest : Request
	{
		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06002F8F RID: 12175 RVA: 0x001F566B File Offset: 0x001F386B
		// (set) Token: 0x06002F90 RID: 12176 RVA: 0x001F5673 File Offset: 0x001F3873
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

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06002F91 RID: 12177 RVA: 0x001F567C File Offset: 0x001F387C
		// (set) Token: 0x06002F92 RID: 12178 RVA: 0x001F5684 File Offset: 0x001F3884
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

		// Token: 0x040021AF RID: 8623
		private string NewPasswordField;

		// Token: 0x040021B0 RID: 8624
		private string UserPrincipalNameField;
	}
}
