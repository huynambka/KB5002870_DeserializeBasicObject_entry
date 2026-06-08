using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000610 RID: 1552
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DomainDnsNullRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class DomainDnsNullRecord : DomainDnsRecord
	{
		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x060038FF RID: 14591 RVA: 0x001FA5BE File Offset: 0x001F87BE
		// (set) Token: 0x06003900 RID: 14592 RVA: 0x001FA5C6 File Offset: 0x001F87C6
		[DataMember]
		public DomainDnsRecordError Error
		{
			get
			{
				return this.ErrorField;
			}
			set
			{
				this.ErrorField = value;
			}
		}

		// Token: 0x040026C8 RID: 9928
		private DomainDnsRecordError ErrorField;
	}
}
