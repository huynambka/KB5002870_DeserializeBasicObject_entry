using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000466 RID: 1126
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "AddDomainRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class AddDomainRequest : Request
	{
		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x060030AC RID: 12460 RVA: 0x001F5FBF File Offset: 0x001F41BF
		// (set) Token: 0x060030AD RID: 12461 RVA: 0x001F5FC7 File Offset: 0x001F41C7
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

		// Token: 0x0400221B RID: 8731
		private Domain DomainField;
	}
}
