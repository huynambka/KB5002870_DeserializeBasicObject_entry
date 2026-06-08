using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D02 RID: 3330
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Site
	{
		// Token: 0x17002A9E RID: 10910
		// (get) Token: 0x06008E65 RID: 36453 RVA: 0x003E2024 File Offset: 0x003E0224
		// (set) Token: 0x06008E66 RID: 36454 RVA: 0x003E202C File Offset: 0x003E022C
		[DataMember(IsRequired = false)]
		public string Name { get; set; }

		// Token: 0x17002A9F RID: 10911
		// (get) Token: 0x06008E67 RID: 36455 RVA: 0x003E2035 File Offset: 0x003E0235
		// (set) Token: 0x06008E68 RID: 36456 RVA: 0x003E203D File Offset: 0x003E023D
		[DataMember(IsRequired = false)]
		public string State { get; set; }

		// Token: 0x17002AA0 RID: 10912
		// (get) Token: 0x06008E69 RID: 36457 RVA: 0x003E2046 File Offset: 0x003E0246
		// (set) Token: 0x06008E6A RID: 36458 RVA: 0x003E204E File Offset: 0x003E024E
		[DataMember(IsRequired = false)]
		public string[] HostNames { get; set; }

		// Token: 0x17002AA1 RID: 10913
		// (get) Token: 0x06008E6B RID: 36459 RVA: 0x003E2057 File Offset: 0x003E0257
		// (set) Token: 0x06008E6C RID: 36460 RVA: 0x003E205F File Offset: 0x003E025F
		[DataMember(IsRequired = false)]
		public string WebSpace { get; set; }

		// Token: 0x17002AA2 RID: 10914
		// (get) Token: 0x06008E6D RID: 36461 RVA: 0x003E2068 File Offset: 0x003E0268
		// (set) Token: 0x06008E6E RID: 36462 RVA: 0x003E2070 File Offset: 0x003E0270
		[DataMember(IsRequired = false)]
		public Uri SelfLink { get; set; }

		// Token: 0x17002AA3 RID: 10915
		// (get) Token: 0x06008E6F RID: 36463 RVA: 0x003E2079 File Offset: 0x003E0279
		// (set) Token: 0x06008E70 RID: 36464 RVA: 0x003E2081 File Offset: 0x003E0281
		[DataMember(IsRequired = false)]
		public string RepositorySiteName { get; set; }
	}
}
