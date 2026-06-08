using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005EF RID: 1519
	[DataContract(Name = "ListContactResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class ListContactResults : ListResults
	{
		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x0600376D RID: 14189 RVA: 0x001F9872 File Offset: 0x001F7A72
		// (set) Token: 0x0600376E RID: 14190 RVA: 0x001F987A File Offset: 0x001F7A7A
		[DataMember]
		public Contact[] Results
		{
			get
			{
				return this.ResultsField;
			}
			set
			{
				this.ResultsField = value;
			}
		}

		// Token: 0x040025E5 RID: 9701
		private Contact[] ResultsField;
	}
}
