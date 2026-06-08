using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003E9 RID: 1001
	[DataContract(Name = "NavigateGroupResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateGroupResultsRequest : Request
	{
		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06002E6B RID: 11883 RVA: 0x001F4CD5 File Offset: 0x001F2ED5
		// (set) Token: 0x06002E6C RID: 11884 RVA: 0x001F4CDD File Offset: 0x001F2EDD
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

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06002E6D RID: 11885 RVA: 0x001F4CE6 File Offset: 0x001F2EE6
		// (set) Token: 0x06002E6E RID: 11886 RVA: 0x001F4CEE File Offset: 0x001F2EEE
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

		// Token: 0x04002139 RID: 8505
		private byte[] ListContextField;

		// Token: 0x0400213A RID: 8506
		private Page PageToNavigateField;
	}
}
