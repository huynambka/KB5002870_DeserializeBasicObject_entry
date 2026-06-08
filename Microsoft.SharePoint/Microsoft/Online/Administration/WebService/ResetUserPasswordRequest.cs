using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200040E RID: 1038
	[DataContract(Name = "ResetUserPasswordRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ResetUserPasswordRequest : Request
	{
		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06002F24 RID: 12068 RVA: 0x001F52E7 File Offset: 0x001F34E7
		// (set) Token: 0x06002F25 RID: 12069 RVA: 0x001F52EF File Offset: 0x001F34EF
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

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06002F26 RID: 12070 RVA: 0x001F52F8 File Offset: 0x001F34F8
		// (set) Token: 0x06002F27 RID: 12071 RVA: 0x001F5300 File Offset: 0x001F3500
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

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06002F28 RID: 12072 RVA: 0x001F5309 File Offset: 0x001F3509
		// (set) Token: 0x06002F29 RID: 12073 RVA: 0x001F5311 File Offset: 0x001F3511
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

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06002F2A RID: 12074 RVA: 0x001F531A File Offset: 0x001F351A
		// (set) Token: 0x06002F2B RID: 12075 RVA: 0x001F5322 File Offset: 0x001F3522
		[DataMember]
		public Guid ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x04002183 RID: 8579
		private bool? ForceChangePasswordField;

		// Token: 0x04002184 RID: 8580
		private bool? ForceChangePasswordOnlyField;

		// Token: 0x04002185 RID: 8581
		private string NewPasswordField;

		// Token: 0x04002186 RID: 8582
		private Guid ObjectIdField;
	}
}
