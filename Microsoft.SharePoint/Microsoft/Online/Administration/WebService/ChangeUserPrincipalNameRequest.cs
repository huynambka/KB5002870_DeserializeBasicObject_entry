using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200040B RID: 1035
	[DebuggerStepThrough]
	[DataContract(Name = "ChangeUserPrincipalNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ChangeUserPrincipalNameRequest : Request
	{
		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06002F0B RID: 12043 RVA: 0x001F5214 File Offset: 0x001F3414
		// (set) Token: 0x06002F0C RID: 12044 RVA: 0x001F521C File Offset: 0x001F341C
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

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06002F0D RID: 12045 RVA: 0x001F5225 File Offset: 0x001F3425
		// (set) Token: 0x06002F0E RID: 12046 RVA: 0x001F522D File Offset: 0x001F342D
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

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06002F0F RID: 12047 RVA: 0x001F5236 File Offset: 0x001F3436
		// (set) Token: 0x06002F10 RID: 12048 RVA: 0x001F523E File Offset: 0x001F343E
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

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06002F11 RID: 12049 RVA: 0x001F5247 File Offset: 0x001F3447
		// (set) Token: 0x06002F12 RID: 12050 RVA: 0x001F524F File Offset: 0x001F344F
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

		// Token: 0x04002178 RID: 8568
		private string ImmutableIdField;

		// Token: 0x04002179 RID: 8569
		private string NewPasswordField;

		// Token: 0x0400217A RID: 8570
		private string NewUserPrincipalNameField;

		// Token: 0x0400217B RID: 8571
		private Guid ObjectIdField;
	}
}
