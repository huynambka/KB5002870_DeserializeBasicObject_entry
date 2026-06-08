using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033ED RID: 13293
	internal class SyncClientInfo
	{
		// Token: 0x1700A033 RID: 41011
		// (get) Token: 0x0601F0FD RID: 127229 RVA: 0x00AB1FA5 File Offset: 0x00AB01A5
		// (set) Token: 0x0601F0FE RID: 127230 RVA: 0x00AB1FAD File Offset: 0x00AB01AD
		public SyncRestrictedFeatures ReadCapabilities { get; set; }

		// Token: 0x1700A034 RID: 41012
		// (get) Token: 0x0601F0FF RID: 127231 RVA: 0x00AB1FB6 File Offset: 0x00AB01B6
		// (set) Token: 0x0601F100 RID: 127232 RVA: 0x00AB1FBE File Offset: 0x00AB01BE
		public SyncRestrictedFeatures WriteCapabilities { get; set; }

		// Token: 0x1700A035 RID: 41013
		// (get) Token: 0x0601F101 RID: 127233 RVA: 0x00AB1FC7 File Offset: 0x00AB01C7
		// (set) Token: 0x0601F102 RID: 127234 RVA: 0x00AB1FCF File Offset: 0x00AB01CF
		public SyncUserAgentType UserAgentType { get; set; }

		// Token: 0x1700A036 RID: 41014
		// (get) Token: 0x0601F103 RID: 127235 RVA: 0x00AB1FD8 File Offset: 0x00AB01D8
		// (set) Token: 0x0601F104 RID: 127236 RVA: 0x00AB1FE0 File Offset: 0x00AB01E0
		public Version Version { get; set; }
	}
}
