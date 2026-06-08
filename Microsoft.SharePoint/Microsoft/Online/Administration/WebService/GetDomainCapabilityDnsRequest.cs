using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000471 RID: 1137
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "GetDomainCapabilityDnsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetDomainCapabilityDnsRequest : Request
	{
		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x060030D7 RID: 12503 RVA: 0x001F6127 File Offset: 0x001F4327
		// (set) Token: 0x060030D8 RID: 12504 RVA: 0x001F612F File Offset: 0x001F432F
		[DataMember]
		public DomainCapabilities Capabilities
		{
			get
			{
				return this.CapabilitiesField;
			}
			set
			{
				this.CapabilitiesField = value;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x060030D9 RID: 12505 RVA: 0x001F6138 File Offset: 0x001F4338
		// (set) Token: 0x060030DA RID: 12506 RVA: 0x001F6140 File Offset: 0x001F4340
		[DataMember]
		public string DomainName
		{
			get
			{
				return this.DomainNameField;
			}
			set
			{
				this.DomainNameField = value;
			}
		}

		// Token: 0x0400222B RID: 8747
		private DomainCapabilities CapabilitiesField;

		// Token: 0x0400222C RID: 8748
		private string DomainNameField;
	}
}
