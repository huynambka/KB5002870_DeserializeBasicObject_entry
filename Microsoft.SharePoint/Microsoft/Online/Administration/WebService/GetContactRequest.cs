using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200045F RID: 1119
	[DebuggerStepThrough]
	[DataContract(Name = "GetContactRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetContactRequest : Request
	{
		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06003093 RID: 12435 RVA: 0x001F5EEE File Offset: 0x001F40EE
		// (set) Token: 0x06003094 RID: 12436 RVA: 0x001F5EF6 File Offset: 0x001F40F6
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

		// Token: 0x04002212 RID: 8722
		private Guid ObjectIdField;
	}
}
