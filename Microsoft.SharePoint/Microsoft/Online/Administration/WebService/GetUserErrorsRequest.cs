using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200041F RID: 1055
	[DataContract(Name = "GetUserErrorsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserErrorsRequest : Request
	{
		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x001F5639 File Offset: 0x001F3839
		// (set) Token: 0x06002F8A RID: 12170 RVA: 0x001F5641 File Offset: 0x001F3841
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

		// Token: 0x040021AD RID: 8621
		private Guid ObjectIdField;
	}
}
