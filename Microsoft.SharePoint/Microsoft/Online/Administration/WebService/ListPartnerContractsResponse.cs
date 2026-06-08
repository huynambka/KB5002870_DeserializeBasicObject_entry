using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004DC RID: 1244
	[DataContract(Name = "ListPartnerContractsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListPartnerContractsResponse : Response
	{
		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x001F6D43 File Offset: 0x001F4F43
		// (set) Token: 0x0600324B RID: 12875 RVA: 0x001F6D4B File Offset: 0x001F4F4B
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

		// Token: 0x040022AF RID: 8879
		private ListPartnerContractResults ReturnValueField;
	}
}
