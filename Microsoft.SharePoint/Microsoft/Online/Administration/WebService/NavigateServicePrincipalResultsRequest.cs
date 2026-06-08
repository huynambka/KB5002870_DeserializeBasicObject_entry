using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003D8 RID: 984
	[DataContract(Name = "NavigateServicePrincipalResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateServicePrincipalResultsRequest : Request
	{
		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06002E2A RID: 11818 RVA: 0x001F4AB5 File Offset: 0x001F2CB5
		// (set) Token: 0x06002E2B RID: 11819 RVA: 0x001F4ABD File Offset: 0x001F2CBD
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

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x001F4AC6 File Offset: 0x001F2CC6
		// (set) Token: 0x06002E2D RID: 11821 RVA: 0x001F4ACE File Offset: 0x001F2CCE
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

		// Token: 0x04002121 RID: 8481
		private byte[] ListContextField;

		// Token: 0x04002122 RID: 8482
		private Page PageToNavigateField;
	}
}
