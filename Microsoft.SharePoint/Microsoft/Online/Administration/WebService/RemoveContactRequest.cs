using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200045E RID: 1118
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RemoveContactRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class RemoveContactRequest : Request
	{
		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06003090 RID: 12432 RVA: 0x001F5ED5 File Offset: 0x001F40D5
		// (set) Token: 0x06003091 RID: 12433 RVA: 0x001F5EDD File Offset: 0x001F40DD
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

		// Token: 0x04002211 RID: 8721
		private Guid ObjectIdField;
	}
}
