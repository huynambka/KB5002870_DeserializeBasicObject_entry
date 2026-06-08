using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005E6 RID: 1510
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListGroupMemberResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class ListGroupMemberResults : ListResults
	{
		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06003752 RID: 14162 RVA: 0x001F9791 File Offset: 0x001F7991
		// (set) Token: 0x06003753 RID: 14163 RVA: 0x001F9799 File Offset: 0x001F7999
		[DataMember]
		public GroupMember[] Results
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

		// Token: 0x040025DC RID: 9692
		private GroupMember[] ResultsField;
	}
}
