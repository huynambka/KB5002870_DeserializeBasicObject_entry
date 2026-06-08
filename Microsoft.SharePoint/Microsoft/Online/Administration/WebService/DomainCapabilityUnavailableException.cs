using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000550 RID: 1360
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "DomainCapabilityUnavailableException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class DomainCapabilityUnavailableException : DomainDataOperationException
	{
		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x0600333C RID: 13116 RVA: 0x001F7512 File Offset: 0x001F5712
		// (set) Token: 0x0600333D RID: 13117 RVA: 0x001F751A File Offset: 0x001F571A
		[DataMember]
		public DomainCapabilities Capability
		{
			get
			{
				return this.CapabilityField;
			}
			set
			{
				this.CapabilityField = value;
			}
		}

		// Token: 0x040022EE RID: 8942
		private DomainCapabilities CapabilityField;
	}
}
