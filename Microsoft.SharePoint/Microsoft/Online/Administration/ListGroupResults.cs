using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005E5 RID: 1509
	[DataContract(Name = "ListGroupResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListGroupResults : ListResults
	{
		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x0600374F RID: 14159 RVA: 0x001F9778 File Offset: 0x001F7978
		// (set) Token: 0x06003750 RID: 14160 RVA: 0x001F9780 File Offset: 0x001F7980
		[DataMember]
		public Group[] Results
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

		// Token: 0x040025DB RID: 9691
		private Group[] ResultsField;
	}
}
