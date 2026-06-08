using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004AF RID: 1199
	[DataContract(Name = "ActivateUserResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ActivateUserResponse : Response
	{
		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x060031A1 RID: 12705 RVA: 0x001F67BD File Offset: 0x001F49BD
		// (set) Token: 0x060031A2 RID: 12706 RVA: 0x001F67C5 File Offset: 0x001F49C5
		[DataMember]
		public ActivateUserResult ReturnValue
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

		// Token: 0x04002271 RID: 8817
		private ActivateUserResult ReturnValueField;
	}
}
