using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003FF RID: 1023
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "NavigateRoleMemberResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigateRoleMemberResultsRequest : Request
	{
		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06002EBF RID: 11967 RVA: 0x001F4F94 File Offset: 0x001F3194
		// (set) Token: 0x06002EC0 RID: 11968 RVA: 0x001F4F9C File Offset: 0x001F319C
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

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06002EC1 RID: 11969 RVA: 0x001F4FA5 File Offset: 0x001F31A5
		// (set) Token: 0x06002EC2 RID: 11970 RVA: 0x001F4FAD File Offset: 0x001F31AD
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

		// Token: 0x04002158 RID: 8536
		private byte[] ListContextField;

		// Token: 0x04002159 RID: 8537
		private Page PageToNavigateField;
	}
}
