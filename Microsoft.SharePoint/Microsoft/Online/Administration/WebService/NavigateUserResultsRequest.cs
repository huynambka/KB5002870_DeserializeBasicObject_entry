using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000419 RID: 1049
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "NavigateUserResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigateUserResultsRequest : Request
	{
		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x001F54F9 File Offset: 0x001F36F9
		// (set) Token: 0x06002F64 RID: 12132 RVA: 0x001F5501 File Offset: 0x001F3701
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

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06002F65 RID: 12133 RVA: 0x001F550A File Offset: 0x001F370A
		// (set) Token: 0x06002F66 RID: 12134 RVA: 0x001F5512 File Offset: 0x001F3712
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

		// Token: 0x0400219D RID: 8605
		private byte[] ListContextField;

		// Token: 0x0400219E RID: 8606
		private Page PageToNavigateField;
	}
}
