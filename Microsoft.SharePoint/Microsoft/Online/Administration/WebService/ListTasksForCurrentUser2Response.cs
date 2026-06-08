using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004A0 RID: 1184
	[DataContract(Name = "ListTasksForCurrentUser2Response", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListTasksForCurrentUser2Response : Response
	{
		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06003174 RID: 12660 RVA: 0x001F6646 File Offset: 0x001F4846
		// (set) Token: 0x06003175 RID: 12661 RVA: 0x001F664E File Offset: 0x001F484E
		[DataMember]
		public string[] ReturnValue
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

		// Token: 0x04002262 RID: 8802
		private string[] ReturnValueField;
	}
}
