using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200045D RID: 1117
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "NavigateDirSyncProvisioningErrorsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigateDirSyncProvisioningErrorsRequest : Request
	{
		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x0600308B RID: 12427 RVA: 0x001F5EAB File Offset: 0x001F40AB
		// (set) Token: 0x0600308C RID: 12428 RVA: 0x001F5EB3 File Offset: 0x001F40B3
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

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x0600308D RID: 12429 RVA: 0x001F5EBC File Offset: 0x001F40BC
		// (set) Token: 0x0600308E RID: 12430 RVA: 0x001F5EC4 File Offset: 0x001F40C4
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

		// Token: 0x0400220F RID: 8719
		private byte[] ListContextField;

		// Token: 0x04002210 RID: 8720
		private Page PageToNavigateField;
	}
}
