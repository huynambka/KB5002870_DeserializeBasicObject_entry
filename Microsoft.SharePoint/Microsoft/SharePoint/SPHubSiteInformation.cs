using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint
{
	// Token: 0x020014BA RID: 5306
	public class SPHubSiteInformation : SPHubSiteCreationInformation
	{
		// Token: 0x170041BA RID: 16826
		// (get) Token: 0x0600D6F3 RID: 55027 RVA: 0x0054E7AD File Offset: 0x0054C9AD
		// (set) Token: 0x0600D6F4 RID: 55028 RVA: 0x0054E7B5 File Offset: 0x0054C9B5
		[JsonProperty("ID")]
		public Guid ID { get; set; }

		// Token: 0x170041BB RID: 16827
		// (get) Token: 0x0600D6F5 RID: 55029 RVA: 0x0054E7BE File Offset: 0x0054C9BE
		// (set) Token: 0x0600D6F6 RID: 55030 RVA: 0x0054E7C6 File Offset: 0x0054C9C6
		[JsonProperty("odata.etag")]
		internal string Version { get; private set; }
	}
}
