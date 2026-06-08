using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200053A RID: 1338
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "DomainCapabilitySetException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class DomainCapabilitySetException : DomainDataOperationException
	{
		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06003320 RID: 13088 RVA: 0x001F742F File Offset: 0x001F562F
		// (set) Token: 0x06003321 RID: 13089 RVA: 0x001F7437 File Offset: 0x001F5637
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

		// Token: 0x040022EB RID: 8939
		private DomainCapabilities CapabilityField;
	}
}
