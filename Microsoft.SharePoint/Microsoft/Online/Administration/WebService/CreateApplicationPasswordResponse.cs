using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004C6 RID: 1222
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "CreateApplicationPasswordResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class CreateApplicationPasswordResponse : Response
	{
		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060031E6 RID: 12774 RVA: 0x001F69FC File Offset: 0x001F4BFC
		// (set) Token: 0x060031E7 RID: 12775 RVA: 0x001F6A04 File Offset: 0x001F4C04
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

		// Token: 0x04002288 RID: 8840
		private string ReturnValueField;
	}
}
