using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200044E RID: 1102
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "PromoteTenantRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class PromoteTenantRequest : Request
	{
		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x0600304C RID: 12364 RVA: 0x001F5C9B File Offset: 0x001F3E9B
		// (set) Token: 0x0600304D RID: 12365 RVA: 0x001F5CA3 File Offset: 0x001F3EA3
		[DataMember]
		public bool DapEnabled
		{
			get
			{
				return this.DapEnabledField;
			}
			set
			{
				this.DapEnabledField = value;
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x0600304E RID: 12366 RVA: 0x001F5CAC File Offset: 0x001F3EAC
		// (set) Token: 0x0600304F RID: 12367 RVA: 0x001F5CB4 File Offset: 0x001F3EB4
		[DataMember]
		public string[] ServiceTypes
		{
			get
			{
				return this.ServiceTypesField;
			}
			set
			{
				this.ServiceTypesField = value;
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06003050 RID: 12368 RVA: 0x001F5CBD File Offset: 0x001F3EBD
		// (set) Token: 0x06003051 RID: 12369 RVA: 0x001F5CC5 File Offset: 0x001F3EC5
		[DataMember]
		public CompanyType TenantType
		{
			get
			{
				return this.TenantTypeField;
			}
			set
			{
				this.TenantTypeField = value;
			}
		}

		// Token: 0x040021F7 RID: 8695
		private bool DapEnabledField;

		// Token: 0x040021F8 RID: 8696
		private string[] ServiceTypesField;

		// Token: 0x040021F9 RID: 8697
		private CompanyType TenantTypeField;
	}
}
