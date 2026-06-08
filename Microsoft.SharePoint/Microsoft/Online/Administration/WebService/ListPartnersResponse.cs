using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004DE RID: 1246
	[DebuggerStepThrough]
	[DataContract(Name = "ListPartnersResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListPartnersResponse : Response
	{
		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06003250 RID: 12880 RVA: 0x001F6D75 File Offset: 0x001F4F75
		// (set) Token: 0x06003251 RID: 12881 RVA: 0x001F6D7D File Offset: 0x001F4F7D
		[DataMember]
		public PartnerInformation[] ReturnValue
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

		// Token: 0x040022B1 RID: 8881
		private PartnerInformation[] ReturnValueField;
	}
}
