using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004CB RID: 1227
	[DataContract(Name = "GetPartnerInformationResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetPartnerInformationResponse : Response
	{
		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06003217 RID: 12823 RVA: 0x001F6B9A File Offset: 0x001F4D9A
		// (set) Token: 0x06003218 RID: 12824 RVA: 0x001F6BA2 File Offset: 0x001F4DA2
		[DataMember]
		public PartnerInformation ReturnValue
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

		// Token: 0x0400229E RID: 8862
		private PartnerInformation ReturnValueField;
	}
}
