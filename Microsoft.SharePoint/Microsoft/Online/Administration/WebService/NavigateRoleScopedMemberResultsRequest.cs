using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000405 RID: 1029
	[DataContract(Name = "NavigateRoleScopedMemberResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateRoleScopedMemberResultsRequest : Request
	{
		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06002EE3 RID: 12003 RVA: 0x001F50C3 File Offset: 0x001F32C3
		// (set) Token: 0x06002EE4 RID: 12004 RVA: 0x001F50CB File Offset: 0x001F32CB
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

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x06002EE5 RID: 12005 RVA: 0x001F50D4 File Offset: 0x001F32D4
		// (set) Token: 0x06002EE6 RID: 12006 RVA: 0x001F50DC File Offset: 0x001F32DC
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

		// Token: 0x04002167 RID: 8551
		private byte[] ListContextField;

		// Token: 0x04002168 RID: 8552
		private Page PageToNavigateField;
	}
}
