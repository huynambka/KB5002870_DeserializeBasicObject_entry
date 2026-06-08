using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000463 RID: 1123
	[DataContract(Name = "NavigateContactResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateContactResultsRequest : Request
	{
		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x060030A1 RID: 12449 RVA: 0x001F5F63 File Offset: 0x001F4163
		// (set) Token: 0x060030A2 RID: 12450 RVA: 0x001F5F6B File Offset: 0x001F416B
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

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x060030A3 RID: 12451 RVA: 0x001F5F74 File Offset: 0x001F4174
		// (set) Token: 0x060030A4 RID: 12452 RVA: 0x001F5F7C File Offset: 0x001F417C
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

		// Token: 0x04002217 RID: 8727
		private byte[] ListContextField;

		// Token: 0x04002218 RID: 8728
		private Page PageToNavigateField;
	}
}
