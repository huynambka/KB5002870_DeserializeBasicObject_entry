using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000418 RID: 1048
	[DebuggerStepThrough]
	[DataContract(Name = "NavigateUserReferenceResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateUserReferenceResultsRequest : Request
	{
		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06002F5E RID: 12126 RVA: 0x001F54CF File Offset: 0x001F36CF
		// (set) Token: 0x06002F5F RID: 12127 RVA: 0x001F54D7 File Offset: 0x001F36D7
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

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06002F60 RID: 12128 RVA: 0x001F54E0 File Offset: 0x001F36E0
		// (set) Token: 0x06002F61 RID: 12129 RVA: 0x001F54E8 File Offset: 0x001F36E8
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

		// Token: 0x0400219B RID: 8603
		private byte[] ListContextField;

		// Token: 0x0400219C RID: 8604
		private Page PageToNavigateField;
	}
}
