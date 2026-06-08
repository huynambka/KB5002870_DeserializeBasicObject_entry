using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000453 RID: 1107
	[DataContract(Name = "AddPartnerRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddPartnerRequest : Request
	{
		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06003061 RID: 12385 RVA: 0x001F5D4B File Offset: 0x001F3F4B
		// (set) Token: 0x06003062 RID: 12386 RVA: 0x001F5D53 File Offset: 0x001F3F53
		[DataMember]
		public AuthorizedService[] AuthorizedServices
		{
			get
			{
				return this.AuthorizedServicesField;
			}
			set
			{
				this.AuthorizedServicesField = value;
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06003063 RID: 12387 RVA: 0x001F5D5C File Offset: 0x001F3F5C
		// (set) Token: 0x06003064 RID: 12388 RVA: 0x001F5D64 File Offset: 0x001F3F64
		[DataMember]
		public ContractType? ContractType
		{
			get
			{
				return this.ContractTypeField;
			}
			set
			{
				this.ContractTypeField = value;
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06003065 RID: 12389 RVA: 0x001F5D6D File Offset: 0x001F3F6D
		// (set) Token: 0x06003066 RID: 12390 RVA: 0x001F5D75 File Offset: 0x001F3F75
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

		// Token: 0x040021FF RID: 8703
		private AuthorizedService[] AuthorizedServicesField;

		// Token: 0x04002200 RID: 8704
		private ContractType? ContractTypeField;

		// Token: 0x04002201 RID: 8705
		private Guid PartnerTenantIdField;
	}
}
