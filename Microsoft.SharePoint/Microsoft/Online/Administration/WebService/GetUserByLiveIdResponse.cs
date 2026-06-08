using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004B0 RID: 1200
	[DataContract(Name = "GetUserByLiveIdResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserByLiveIdResponse : Response
	{
		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x060031A4 RID: 12708 RVA: 0x001F67D6 File Offset: 0x001F49D6
		// (set) Token: 0x060031A5 RID: 12709 RVA: 0x001F67DE File Offset: 0x001F49DE
		[DataMember]
		public User ReturnValue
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

		// Token: 0x04002272 RID: 8818
		private User ReturnValueField;
	}
}
