using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200054A RID: 1354
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DomainCapabilityUnsetException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class DomainCapabilityUnsetException : DomainDataOperationException
	{
		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06003332 RID: 13106 RVA: 0x001F74C0 File Offset: 0x001F56C0
		// (set) Token: 0x06003333 RID: 13107 RVA: 0x001F74C8 File Offset: 0x001F56C8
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

		// Token: 0x040022EC RID: 8940
		private DomainCapabilities CapabilityField;
	}
}
