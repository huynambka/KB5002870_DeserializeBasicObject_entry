using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000464 RID: 1124
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "GetContactErrorsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetContactErrorsRequest : Request
	{
		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x001F5F8D File Offset: 0x001F418D
		// (set) Token: 0x060030A7 RID: 12455 RVA: 0x001F5F95 File Offset: 0x001F4195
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

		// Token: 0x04002219 RID: 8729
		private Guid ObjectIdField;
	}
}
