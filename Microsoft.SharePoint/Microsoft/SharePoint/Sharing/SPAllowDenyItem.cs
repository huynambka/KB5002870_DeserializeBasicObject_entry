using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E71 RID: 7793
	internal class SPAllowDenyItem : IEquatable<SPAllowDenyItem>
	{
		// Token: 0x17005D2C RID: 23852
		// (get) Token: 0x060133C7 RID: 78791 RVA: 0x007637A3 File Offset: 0x007619A3
		// (set) Token: 0x060133C8 RID: 78792 RVA: 0x007637AB File Offset: 0x007619AB
		public Guid SiteIdGuid { get; set; }

		// Token: 0x17005D2D RID: 23853
		// (get) Token: 0x060133C9 RID: 78793 RVA: 0x007637B4 File Offset: 0x007619B4
		// (set) Token: 0x060133CA RID: 78794 RVA: 0x007637BC File Offset: 0x007619BC
		public string DomainName { get; set; }

		// Token: 0x060133CB RID: 78795 RVA: 0x007637C5 File Offset: 0x007619C5
		public bool Equals(SPAllowDenyItem item)
		{
			return item != null && this.SiteIdGuid == item.SiteIdGuid && string.Equals(this.DomainName, item.DomainName, StringComparison.OrdinalIgnoreCase);
		}
	}
}
