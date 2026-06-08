using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000454 RID: 1108
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RemovePartnerRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class RemovePartnerRequest : Request
	{
		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06003068 RID: 12392 RVA: 0x001F5D86 File Offset: 0x001F3F86
		// (set) Token: 0x06003069 RID: 12393 RVA: 0x001F5D8E File Offset: 0x001F3F8E
		[DataMember]
		public Guid ContractId
		{
			get
			{
				return this.ContractIdField;
			}
			set
			{
				this.ContractIdField = value;
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x001F5D97 File Offset: 0x001F3F97
		// (set) Token: 0x0600306B RID: 12395 RVA: 0x001F5D9F File Offset: 0x001F3F9F
		[DataMember]
		public Guid PartnerTenantId
		{
			get
			{
				return this.PartnerTenantIdField;
			}
			set
			{
				this.PartnerTenantIdField = value;
			}
		}

		// Token: 0x04002202 RID: 8706
		private Guid ContractIdField;

		// Token: 0x04002203 RID: 8707
		private Guid PartnerTenantIdField;
	}
}
