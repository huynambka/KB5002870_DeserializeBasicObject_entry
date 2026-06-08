using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000590 RID: 1424
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "PartnerContractSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class PartnerContractSearchDefinition : SearchDefinition
	{
		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06003432 RID: 13362 RVA: 0x001F7D1E File Offset: 0x001F5F1E
		// (set) Token: 0x06003433 RID: 13363 RVA: 0x001F7D26 File Offset: 0x001F5F26
		[DataMember]
		public string DomainName
		{
			get
			{
				return this.DomainNameField;
			}
			set
			{
				this.DomainNameField = value;
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06003434 RID: 13364 RVA: 0x001F7D2F File Offset: 0x001F5F2F
		// (set) Token: 0x06003435 RID: 13365 RVA: 0x001F7D37 File Offset: 0x001F5F37
		[DataMember]
		public Guid? ManagedTenantId
		{
			get
			{
				return this.ManagedTenantIdField;
			}
			set
			{
				this.ManagedTenantIdField = value;
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06003436 RID: 13366 RVA: 0x001F7D40 File Offset: 0x001F5F40
		// (set) Token: 0x06003437 RID: 13367 RVA: 0x001F7D48 File Offset: 0x001F5F48
		[DataMember]
		public PartnerContractSearchKey SearchKey
		{
			get
			{
				return this.SearchKeyField;
			}
			set
			{
				this.SearchKeyField = value;
			}
		}

		// Token: 0x0400236D RID: 9069
		private string DomainNameField;

		// Token: 0x0400236E RID: 9070
		private Guid? ManagedTenantIdField;

		// Token: 0x0400236F RID: 9071
		private PartnerContractSearchKey SearchKeyField;
	}
}
