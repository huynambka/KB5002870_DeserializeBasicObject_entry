using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004D8 RID: 1240
	[DataContract(Name = "ListAccountSkusResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListAccountSkusResponse : Response
	{
		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x0600323E RID: 12862 RVA: 0x001F6CDF File Offset: 0x001F4EDF
		// (set) Token: 0x0600323F RID: 12863 RVA: 0x001F6CE7 File Offset: 0x001F4EE7
		[DataMember]
		public AccountSkuDetails[] ReturnValue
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

		// Token: 0x040022AB RID: 8875
		private AccountSkuDetails[] ReturnValueField;
	}
}
