using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000737 RID: 1847
	internal class SPAppPermissionRequestPrincipalCreationInfo
	{
		// Token: 0x170013C1 RID: 5057
		// (get) Token: 0x06004835 RID: 18485 RVA: 0x00237B56 File Offset: 0x00235D56
		// (set) Token: 0x06004836 RID: 18486 RVA: 0x00237B5E File Offset: 0x00235D5E
		public bool InternalAppPrincipal { get; set; }

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x06004837 RID: 18487 RVA: 0x00237B67 File Offset: 0x00235D67
		public List<string> EndpointAuthorities
		{
			get
			{
				return this.m_endpointAuthorities;
			}
		}

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x06004838 RID: 18488 RVA: 0x00237B6F File Offset: 0x00235D6F
		// (set) Token: 0x06004839 RID: 18489 RVA: 0x00237B77 File Offset: 0x00235D77
		public string RedirectUrl { get; set; }

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x0600483A RID: 18490 RVA: 0x00237B80 File Offset: 0x00235D80
		// (set) Token: 0x0600483B RID: 18491 RVA: 0x00237B88 File Offset: 0x00235D88
		public string AppSecret { get; set; }

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x0600483C RID: 18492 RVA: 0x00237B91 File Offset: 0x00235D91
		// (set) Token: 0x0600483D RID: 18493 RVA: 0x00237B99 File Offset: 0x00235D99
		public bool AutoDeployed { get; set; }

		// Token: 0x04002D27 RID: 11559
		private List<string> m_endpointAuthorities = new List<string>();
	}
}
