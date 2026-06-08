using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004F5 RID: 1269
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "VerifyDomainCapabilityResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class VerifyDomainCapabilityResponse : Response
	{
		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06003295 RID: 12949 RVA: 0x001F6FB4 File Offset: 0x001F51B4
		// (set) Token: 0x06003296 RID: 12950 RVA: 0x001F6FBC File Offset: 0x001F51BC
		[DataMember]
		public DomainDnsStatus[] ReturnValue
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

		// Token: 0x040022C8 RID: 8904
		private DomainDnsStatus[] ReturnValueField;
	}
}
