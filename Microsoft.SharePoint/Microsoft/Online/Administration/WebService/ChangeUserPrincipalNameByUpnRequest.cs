using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200040C RID: 1036
	[DataContract(Name = "ChangeUserPrincipalNameByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ChangeUserPrincipalNameByUpnRequest : Request
	{
		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06002F14 RID: 12052 RVA: 0x001F5260 File Offset: 0x001F3460
		// (set) Token: 0x06002F15 RID: 12053 RVA: 0x001F5268 File Offset: 0x001F3468
		[DataMember]
		public string ImmutableId
		{
			get
			{
				return this.ImmutableIdField;
			}
			set
			{
				this.ImmutableIdField = value;
			}
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06002F16 RID: 12054 RVA: 0x001F5271 File Offset: 0x001F3471
		// (set) Token: 0x06002F17 RID: 12055 RVA: 0x001F5279 File Offset: 0x001F3479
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

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06002F18 RID: 12056 RVA: 0x001F5282 File Offset: 0x001F3482
		// (set) Token: 0x06002F19 RID: 12057 RVA: 0x001F528A File Offset: 0x001F348A
		[DataMember]
		public string NewUserPrincipalName
		{
			get
			{
				return this.NewUserPrincipalNameField;
			}
			set
			{
				this.NewUserPrincipalNameField = value;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06002F1A RID: 12058 RVA: 0x001F5293 File Offset: 0x001F3493
		// (set) Token: 0x06002F1B RID: 12059 RVA: 0x001F529B File Offset: 0x001F349B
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

		// Token: 0x0400217C RID: 8572
		private string ImmutableIdField;

		// Token: 0x0400217D RID: 8573
		private string NewPasswordField;

		// Token: 0x0400217E RID: 8574
		private string NewUserPrincipalNameField;

		// Token: 0x0400217F RID: 8575
		private string UserPrincipalNameField;
	}
}
