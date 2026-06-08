using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200060F RID: 1551
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DomainDnsCnameRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class DomainDnsCnameRecord : DomainDnsRecord
	{
		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x060038FC RID: 14588 RVA: 0x001FA5A5 File Offset: 0x001F87A5
		// (set) Token: 0x060038FD RID: 14589 RVA: 0x001FA5AD File Offset: 0x001F87AD
		[DataMember]
		public string CanonicalName
		{
			get
			{
				return this.CanonicalNameField;
			}
			set
			{
				this.CanonicalNameField = value;
			}
		}

		// Token: 0x040026C7 RID: 9927
		private string CanonicalNameField;
	}
}
