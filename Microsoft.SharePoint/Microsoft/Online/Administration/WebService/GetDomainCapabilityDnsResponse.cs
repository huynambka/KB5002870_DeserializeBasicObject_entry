using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004F3 RID: 1267
	[DataContract(Name = "GetDomainCapabilityDnsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetDomainCapabilityDnsResponse : Response
	{
		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x0600328F RID: 12943 RVA: 0x001F6F82 File Offset: 0x001F5182
		// (set) Token: 0x06003290 RID: 12944 RVA: 0x001F6F8A File Offset: 0x001F518A
		[DataMember]
		public DomainDnsRecord[] ReturnValue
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

		// Token: 0x040022C6 RID: 8902
		private DomainDnsRecord[] ReturnValueField;
	}
}
