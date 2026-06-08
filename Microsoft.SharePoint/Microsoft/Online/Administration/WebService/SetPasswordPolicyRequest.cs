using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000458 RID: 1112
	[DataContract(Name = "SetPasswordPolicyRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class SetPasswordPolicyRequest : Request
	{
		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06003078 RID: 12408 RVA: 0x001F5E0C File Offset: 0x001F400C
		// (set) Token: 0x06003079 RID: 12409 RVA: 0x001F5E14 File Offset: 0x001F4014
		[DataMember]
		public string DomainName
		{
			get
			{
				return this.DomainNameField;
			}
			set
			{
				this.DomainNameField = value;
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x0600307A RID: 12410 RVA: 0x001F5E1D File Offset: 0x001F401D
		// (set) Token: 0x0600307B RID: 12411 RVA: 0x001F5E25 File Offset: 0x001F4025
		[DataMember]
		public PasswordPolicy Policy
		{
			get
			{
				return this.PolicyField;
			}
			set
			{
				this.PolicyField = value;
			}
		}

		// Token: 0x04002208 RID: 8712
		private string DomainNameField;

		// Token: 0x04002209 RID: 8713
		private PasswordPolicy PolicyField;
	}
}
