using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003EF RID: 1007
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "NavigateGroupReferenceResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class NavigateGroupReferenceResultsRequest : Request
	{
		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06002E85 RID: 11909 RVA: 0x001F4DAF File Offset: 0x001F2FAF
		// (set) Token: 0x06002E86 RID: 11910 RVA: 0x001F4DB7 File Offset: 0x001F2FB7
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

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06002E87 RID: 11911 RVA: 0x001F4DC0 File Offset: 0x001F2FC0
		// (set) Token: 0x06002E88 RID: 11912 RVA: 0x001F4DC8 File Offset: 0x001F2FC8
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

		// Token: 0x04002143 RID: 8515
		private byte[] ListContextField;

		// Token: 0x04002144 RID: 8516
		private Page PageToNavigateField;
	}
}
