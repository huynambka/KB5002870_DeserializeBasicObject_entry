using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003ED RID: 1005
	[DebuggerStepThrough]
	[DataContract(Name = "NavigateGroupMemberResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateGroupMemberResultsRequest : Request
	{
		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06002E7D RID: 11901 RVA: 0x001F4D6C File Offset: 0x001F2F6C
		// (set) Token: 0x06002E7E RID: 11902 RVA: 0x001F4D74 File Offset: 0x001F2F74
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

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06002E7F RID: 11903 RVA: 0x001F4D7D File Offset: 0x001F2F7D
		// (set) Token: 0x06002E80 RID: 11904 RVA: 0x001F4D85 File Offset: 0x001F2F85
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

		// Token: 0x04002140 RID: 8512
		private byte[] ListContextField;

		// Token: 0x04002141 RID: 8513
		private Page PageToNavigateField;
	}
}
