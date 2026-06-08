using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004F4 RID: 1268
	[DataContract(Name = "GetDomainVerificationDnsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class GetDomainVerificationDnsResponse : Response
	{
		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06003292 RID: 12946 RVA: 0x001F6F9B File Offset: 0x001F519B
		// (set) Token: 0x06003293 RID: 12947 RVA: 0x001F6FA3 File Offset: 0x001F51A3
		[DataMember]
		public DomainDnsRecord ReturnValue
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

		// Token: 0x040022C7 RID: 8903
		private DomainDnsRecord ReturnValueField;
	}
}
