using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000452 RID: 1106
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "NavigatePartnerContractsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigatePartnerContractsRequest : Request
	{
		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x001F5D21 File Offset: 0x001F3F21
		// (set) Token: 0x0600305D RID: 12381 RVA: 0x001F5D29 File Offset: 0x001F3F29
		[DataMember]
		public byte[] ListContext
		{
			get
			{
				return this.ListContextField;
			}
			set
			{
				this.ListContextField = value;
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x0600305E RID: 12382 RVA: 0x001F5D32 File Offset: 0x001F3F32
		// (set) Token: 0x0600305F RID: 12383 RVA: 0x001F5D3A File Offset: 0x001F3F3A
		[DataMember]
		public Page PageToNavigate
		{
			get
			{
				return this.PageToNavigateField;
			}
			set
			{
				this.PageToNavigateField = value;
			}
		}

		// Token: 0x040021FD RID: 8701
		private byte[] ListContextField;

		// Token: 0x040021FE RID: 8702
		private Page PageToNavigateField;
	}
}
