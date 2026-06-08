using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004DD RID: 1245
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "NavigatePartnerContractsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigatePartnerContractsResponse : Response
	{
		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x0600324D RID: 12877 RVA: 0x001F6D5C File Offset: 0x001F4F5C
		// (set) Token: 0x0600324E RID: 12878 RVA: 0x001F6D64 File Offset: 0x001F4F64
		[DataMember]
		public ListPartnerContractResults ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x040022B0 RID: 8880
		private ListPartnerContractResults ReturnValueField;
	}
}
