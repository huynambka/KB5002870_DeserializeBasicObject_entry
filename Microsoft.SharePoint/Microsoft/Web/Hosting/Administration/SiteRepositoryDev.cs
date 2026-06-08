using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D05 RID: 3333
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class SiteRepositoryDev
	{
		// Token: 0x17002AAD RID: 10925
		// (get) Token: 0x06008E87 RID: 36487 RVA: 0x003E2144 File Offset: 0x003E0344
		// (set) Token: 0x06008E88 RID: 36488 RVA: 0x003E214C File Offset: 0x003E034C
		[DataMember(IsRequired = false)]
		public string WebRootSubPath { get; set; }

		// Token: 0x17002AAE RID: 10926
		// (get) Token: 0x06008E89 RID: 36489 RVA: 0x003E2155 File Offset: 0x003E0355
		// (set) Token: 0x06008E8A RID: 36490 RVA: 0x003E215D File Offset: 0x003E035D
		[DataMember(IsRequired = false)]
		public Uri SiteUri { get; set; }
	}
}
