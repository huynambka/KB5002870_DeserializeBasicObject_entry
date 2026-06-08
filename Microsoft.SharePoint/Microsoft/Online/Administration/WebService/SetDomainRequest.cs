using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200046B RID: 1131
	[DebuggerStepThrough]
	[DataContract(Name = "SetDomainRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetDomainRequest : Request
	{
		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x060030BF RID: 12479 RVA: 0x001F605E File Offset: 0x001F425E
		// (set) Token: 0x060030C0 RID: 12480 RVA: 0x001F6066 File Offset: 0x001F4266
		[DataMember]
		public Domain Domain
		{
			get
			{
				return this.DomainField;
			}
			set
			{
				this.DomainField = value;
			}
		}

		// Token: 0x04002222 RID: 8738
		private Domain DomainField;
	}
}
