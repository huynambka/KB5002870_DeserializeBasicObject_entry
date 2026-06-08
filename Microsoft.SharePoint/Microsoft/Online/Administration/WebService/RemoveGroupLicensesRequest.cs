using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000476 RID: 1142
	[DebuggerStepThrough]
	[DataContract(Name = "RemoveGroupLicensesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveGroupLicensesRequest : Request
	{
		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x060030F2 RID: 12530 RVA: 0x001F620A File Offset: 0x001F440A
		// (set) Token: 0x060030F3 RID: 12531 RVA: 0x001F6212 File Offset: 0x001F4412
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

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x060030F4 RID: 12532 RVA: 0x001F621B File Offset: 0x001F441B
		// (set) Token: 0x060030F5 RID: 12533 RVA: 0x001F6223 File Offset: 0x001F4423
		[DataMember]
		public AccountSkuIdentifier[] RemoveLicenses
		{
			get
			{
				return this.RemoveLicensesField;
			}
			set
			{
				this.RemoveLicensesField = value;
			}
		}

		// Token: 0x04002236 RID: 8758
		private Guid ObjectIdField;

		// Token: 0x04002237 RID: 8759
		private AccountSkuIdentifier[] RemoveLicensesField;
	}
}
