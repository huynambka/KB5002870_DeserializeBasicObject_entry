using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005EE RID: 1518
	[DebuggerStepThrough]
	[DataContract(Name = "ListObjectsWithDirSyncErrorResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListObjectsWithDirSyncErrorResults : ListResults
	{
		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x0600376A RID: 14186 RVA: 0x001F9859 File Offset: 0x001F7A59
		// (set) Token: 0x0600376B RID: 14187 RVA: 0x001F9861 File Offset: 0x001F7A61
		[DataMember]
		public ObjectWithDirSyncErrors[] Results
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

		// Token: 0x040025E4 RID: 9700
		private ObjectWithDirSyncErrors[] ResultsField;
	}
}
