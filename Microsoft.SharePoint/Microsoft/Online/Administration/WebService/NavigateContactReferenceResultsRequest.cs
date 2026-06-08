using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000462 RID: 1122
	[DataContract(Name = "NavigateContactReferenceResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateContactReferenceResultsRequest : Request
	{
		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x001F5F39 File Offset: 0x001F4139
		// (set) Token: 0x0600309D RID: 12445 RVA: 0x001F5F41 File Offset: 0x001F4141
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

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x001F5F4A File Offset: 0x001F414A
		// (set) Token: 0x0600309F RID: 12447 RVA: 0x001F5F52 File Offset: 0x001F4152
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

		// Token: 0x04002215 RID: 8725
		private byte[] ListContextField;

		// Token: 0x04002216 RID: 8726
		private Page PageToNavigateField;
	}
}
