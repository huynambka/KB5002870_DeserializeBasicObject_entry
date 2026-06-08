using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004A6 RID: 1190
	[DataContract(Name = "AddUserResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddUserResponse : Response
	{
		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06003186 RID: 12678 RVA: 0x001F66DC File Offset: 0x001F48DC
		// (set) Token: 0x06003187 RID: 12679 RVA: 0x001F66E4 File Offset: 0x001F48E4
		[DataMember]
		public string ReturnValue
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

		// Token: 0x04002268 RID: 8808
		private string ReturnValueField;
	}
}
