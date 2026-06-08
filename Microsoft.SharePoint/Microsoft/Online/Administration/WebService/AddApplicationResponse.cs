using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004D4 RID: 1236
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddApplicationResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class AddApplicationResponse : Response
	{
		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06003232 RID: 12850 RVA: 0x001F6C7B File Offset: 0x001F4E7B
		// (set) Token: 0x06003233 RID: 12851 RVA: 0x001F6C83 File Offset: 0x001F4E83
		[DataMember]
		public Application ReturnValue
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

		// Token: 0x040022A7 RID: 8871
		private Application ReturnValueField;
	}
}
