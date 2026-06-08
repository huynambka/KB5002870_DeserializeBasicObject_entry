using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005E8 RID: 1512
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListRoleMemberResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class ListRoleMemberResults : ListResults
	{
		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06003758 RID: 14168 RVA: 0x001F97C3 File Offset: 0x001F79C3
		// (set) Token: 0x06003759 RID: 14169 RVA: 0x001F97CB File Offset: 0x001F79CB
		[DataMember]
		public RoleMember[] Results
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

		// Token: 0x040025DE RID: 9694
		private RoleMember[] ResultsField;
	}
}
