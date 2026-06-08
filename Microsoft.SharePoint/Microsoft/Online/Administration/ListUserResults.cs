using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005EA RID: 1514
	[DebuggerStepThrough]
	[DataContract(Name = "ListUserResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListUserResults : ListResults
	{
		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x0600375E RID: 14174 RVA: 0x001F97F5 File Offset: 0x001F79F5
		// (set) Token: 0x0600375F RID: 14175 RVA: 0x001F97FD File Offset: 0x001F79FD
		[DataMember]
		public User[] Results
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

		// Token: 0x040025E0 RID: 9696
		private User[] ResultsField;
	}
}
