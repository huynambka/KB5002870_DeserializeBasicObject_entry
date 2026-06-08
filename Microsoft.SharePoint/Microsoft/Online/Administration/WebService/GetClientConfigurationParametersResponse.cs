using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004BC RID: 1212
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetClientConfigurationParametersResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetClientConfigurationParametersResponse : Response
	{
		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x060031C8 RID: 12744 RVA: 0x001F6902 File Offset: 0x001F4B02
		// (set) Token: 0x060031C9 RID: 12745 RVA: 0x001F690A File Offset: 0x001F4B0A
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

		// Token: 0x0400227E RID: 8830
		private string ReturnValueField;
	}
}
