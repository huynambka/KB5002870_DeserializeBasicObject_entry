using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000451 RID: 1105
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListPartnerContractsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ListPartnerContractsRequest : Request
	{
		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06003059 RID: 12377 RVA: 0x001F5D08 File Offset: 0x001F3F08
		// (set) Token: 0x0600305A RID: 12378 RVA: 0x001F5D10 File Offset: 0x001F3F10
		[DataMember]
		public PartnerContractSearchDefinition PartnerContractSearchDefinition
		{
			get
			{
				return this.PartnerContractSearchDefinitionField;
			}
			set
			{
				this.PartnerContractSearchDefinitionField = value;
			}
		}

		// Token: 0x040021FC RID: 8700
		private PartnerContractSearchDefinition PartnerContractSearchDefinitionField;
	}
}
