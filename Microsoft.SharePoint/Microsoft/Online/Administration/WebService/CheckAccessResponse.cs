using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004A1 RID: 1185
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "CheckAccessResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class CheckAccessResponse : Response
	{
		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06003177 RID: 12663 RVA: 0x001F665F File Offset: 0x001F485F
		// (set) Token: 0x06003178 RID: 12664 RVA: 0x001F6667 File Offset: 0x001F4867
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

		// Token: 0x04002263 RID: 8803
		private bool ReturnValueField;
	}
}
