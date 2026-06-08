using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000551 RID: 1361
	[DataContract(Name = "DomainOverlappingOperationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class DomainOverlappingOperationException : DomainDataOperationException
	{
		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x0600333F RID: 13119 RVA: 0x001F752B File Offset: 0x001F572B
		// (set) Token: 0x06003340 RID: 13120 RVA: 0x001F7533 File Offset: 0x001F5733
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

		// Token: 0x040022EF RID: 8943
		private DomainCapabilities CapabilityField;
	}
}
