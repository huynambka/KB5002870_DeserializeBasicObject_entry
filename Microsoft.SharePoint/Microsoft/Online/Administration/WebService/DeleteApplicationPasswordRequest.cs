using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003BC RID: 956
	[DataContract(Name = "DeleteApplicationPasswordRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class DeleteApplicationPasswordRequest : Request
	{
		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06002D9C RID: 11676 RVA: 0x001F460C File Offset: 0x001F280C
		// (set) Token: 0x06002D9D RID: 11677 RVA: 0x001F4614 File Offset: 0x001F2814
		[DataMember]
		public string PasswordId
		{
			get
			{
				return this.PasswordIdField;
			}
			set
			{
				this.PasswordIdField = value;
			}
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06002D9E RID: 11678 RVA: 0x001F461D File Offset: 0x001F281D
		// (set) Token: 0x06002D9F RID: 11679 RVA: 0x001F4625 File Offset: 0x001F2825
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

		// Token: 0x040020E8 RID: 8424
		private string PasswordIdField;

		// Token: 0x040020E9 RID: 8425
		private string UserPrincipalNameField;
	}
}
