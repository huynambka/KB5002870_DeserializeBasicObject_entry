using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000477 RID: 1143
	[DataContract(Name = "SetGroupLicensesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetGroupLicensesRequest : Request
	{
		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x060030F7 RID: 12535 RVA: 0x001F6234 File Offset: 0x001F4434
		// (set) Token: 0x060030F8 RID: 12536 RVA: 0x001F623C File Offset: 0x001F443C
		[DataMember]
		public AccountSkuIdentifier[] AddLicenses
		{
			get
			{
				return this.AddLicensesField;
			}
			set
			{
				this.AddLicensesField = value;
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x060030F9 RID: 12537 RVA: 0x001F6245 File Offset: 0x001F4445
		// (set) Token: 0x060030FA RID: 12538 RVA: 0x001F624D File Offset: 0x001F444D
		[DataMember]
		public Guid ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x04002238 RID: 8760
		private AccountSkuIdentifier[] AddLicensesField;

		// Token: 0x04002239 RID: 8761
		private Guid ObjectIdField;
	}
}
