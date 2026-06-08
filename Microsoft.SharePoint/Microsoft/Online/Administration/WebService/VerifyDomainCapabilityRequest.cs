using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000473 RID: 1139
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "VerifyDomainCapabilityRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class VerifyDomainCapabilityRequest : Request
	{
		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x060030E1 RID: 12513 RVA: 0x001F617B File Offset: 0x001F437B
		// (set) Token: 0x060030E2 RID: 12514 RVA: 0x001F6183 File Offset: 0x001F4383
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

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x060030E3 RID: 12515 RVA: 0x001F618C File Offset: 0x001F438C
		// (set) Token: 0x060030E4 RID: 12516 RVA: 0x001F6194 File Offset: 0x001F4394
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

		// Token: 0x0400222F RID: 8751
		private DomainCapabilities CapabilitiesField;

		// Token: 0x04002230 RID: 8752
		private string DomainNameField;
	}
}
