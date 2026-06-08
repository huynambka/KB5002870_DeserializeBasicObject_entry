using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000444 RID: 1092
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ListAccountSkusRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListAccountSkusRequest : Request
	{
		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x0600302A RID: 12330 RVA: 0x001F5B7F File Offset: 0x001F3D7F
		// (set) Token: 0x0600302B RID: 12331 RVA: 0x001F5B87 File Offset: 0x001F3D87
		[DataMember]
		public Guid? AccountId
		{
			get
			{
				return this.AccountIdField;
			}
			set
			{
				this.AccountIdField = value;
			}
		}

		// Token: 0x040021EB RID: 8683
		private Guid? AccountIdField;
	}
}
