using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000445 RID: 1093
	[DebuggerStepThrough]
	[DataContract(Name = "SetPartnerContractRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetPartnerContractRequest : Request
	{
		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x0600302D RID: 12333 RVA: 0x001F5B98 File Offset: 0x001F3D98
		// (set) Token: 0x0600302E RID: 12334 RVA: 0x001F5BA0 File Offset: 0x001F3DA0
		[DataMember]
		public PartnerContract Contract
		{
			get
			{
				return this.ContractField;
			}
			set
			{
				this.ContractField = value;
			}
		}

		// Token: 0x040021EC RID: 8684
		private PartnerContract ContractField;
	}
}
