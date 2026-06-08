using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200040F RID: 1039
	[DataContract(Name = "ResetUserPasswordByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ResetUserPasswordByUpnRequest : Request
	{
		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06002F2D RID: 12077 RVA: 0x001F5333 File Offset: 0x001F3533
		// (set) Token: 0x06002F2E RID: 12078 RVA: 0x001F533B File Offset: 0x001F353B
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

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06002F2F RID: 12079 RVA: 0x001F5344 File Offset: 0x001F3544
		// (set) Token: 0x06002F30 RID: 12080 RVA: 0x001F534C File Offset: 0x001F354C
		[DataMember]
		public bool? ForceChangePasswordOnly
		{
			get
			{
				return this.ForceChangePasswordOnlyField;
			}
			set
			{
				this.ForceChangePasswordOnlyField = value;
			}
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06002F31 RID: 12081 RVA: 0x001F5355 File Offset: 0x001F3555
		// (set) Token: 0x06002F32 RID: 12082 RVA: 0x001F535D File Offset: 0x001F355D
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

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06002F33 RID: 12083 RVA: 0x001F5366 File Offset: 0x001F3566
		// (set) Token: 0x06002F34 RID: 12084 RVA: 0x001F536E File Offset: 0x001F356E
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

		// Token: 0x04002187 RID: 8583
		private bool? ForceChangePasswordField;

		// Token: 0x04002188 RID: 8584
		private bool? ForceChangePasswordOnlyField;

		// Token: 0x04002189 RID: 8585
		private string NewPasswordField;

		// Token: 0x0400218A RID: 8586
		private string UserPrincipalNameField;
	}
}
