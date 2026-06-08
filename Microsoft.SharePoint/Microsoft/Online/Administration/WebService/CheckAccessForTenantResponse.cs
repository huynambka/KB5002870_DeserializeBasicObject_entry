using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004CA RID: 1226
	[DataContract(Name = "CheckAccessForTenantResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class CheckAccessForTenantResponse : Response
	{
		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06003212 RID: 12818 RVA: 0x001F6B70 File Offset: 0x001F4D70
		// (set) Token: 0x06003213 RID: 12819 RVA: 0x001F6B78 File Offset: 0x001F4D78
		[DataMember]
		public Guid CompanyContextId
		{
			get
			{
				return this.CompanyContextIdField;
			}
			set
			{
				this.CompanyContextIdField = value;
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06003214 RID: 12820 RVA: 0x001F6B81 File Offset: 0x001F4D81
		// (set) Token: 0x06003215 RID: 12821 RVA: 0x001F6B89 File Offset: 0x001F4D89
		[DataMember]
		public bool ReturnValue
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

		// Token: 0x0400229C RID: 8860
		private Guid CompanyContextIdField;

		// Token: 0x0400229D RID: 8861
		private bool ReturnValueField;
	}
}
