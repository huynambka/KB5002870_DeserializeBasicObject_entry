using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005E9 RID: 1513
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ListRoleScopedMemberResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class ListRoleScopedMemberResults : ListResults
	{
		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x0600375B RID: 14171 RVA: 0x001F97DC File Offset: 0x001F79DC
		// (set) Token: 0x0600375C RID: 14172 RVA: 0x001F97E4 File Offset: 0x001F79E4
		[DataMember]
		public RoleScopedMember[] Results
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

		// Token: 0x040025DF RID: 9695
		private RoleScopedMember[] ResultsField;
	}
}
