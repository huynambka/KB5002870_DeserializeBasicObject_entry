using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000612 RID: 1554
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DomainDnsTxtRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class DomainDnsTxtRecord : DomainDnsRecord
	{
		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x0600390F RID: 14607 RVA: 0x001FA645 File Offset: 0x001F8845
		// (set) Token: 0x06003910 RID: 14608 RVA: 0x001FA64D File Offset: 0x001F884D
		[DataMember]
		public string Text
		{
			get
			{
				return this.TextField;
			}
			set
			{
				this.TextField = value;
			}
		}

		// Token: 0x040026CF RID: 9935
		private string TextField;
	}
}
