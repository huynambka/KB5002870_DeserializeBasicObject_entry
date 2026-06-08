using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000470 RID: 1136
	[DataContract(Name = "ListDomainsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListDomainsRequest : Request
	{
		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x060030D4 RID: 12500 RVA: 0x001F610E File Offset: 0x001F430E
		// (set) Token: 0x060030D5 RID: 12501 RVA: 0x001F6116 File Offset: 0x001F4316
		[DataMember]
		public DomainSearchFilter SearchFilter
		{
			get
			{
				return this.SearchFilterField;
			}
			set
			{
				this.SearchFilterField = value;
			}
		}

		// Token: 0x0400222A RID: 8746
		private DomainSearchFilter SearchFilterField;
	}
}
