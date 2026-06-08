using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009CD RID: 2509
	internal class GrantSiteAdminInScope : IDisposable
	{
		// Token: 0x060067AF RID: 26543 RVA: 0x0030E59D File Offset: 0x0030C79D
		public GrantSiteAdminInScope(SPSite site)
		{
			this.m_site = site;
			this.prevOpMode = this.m_site.AdministratorOperationMode;
			this.m_site.AdministratorOperationMode = true;
		}

		// Token: 0x060067B0 RID: 26544 RVA: 0x0030E5C9 File Offset: 0x0030C7C9
		public void Dispose()
		{
			this.m_site.AdministratorOperationMode = this.prevOpMode;
		}

		// Token: 0x04003DA3 RID: 15779
		private SPSite m_site;

		// Token: 0x04003DA4 RID: 15780
		private bool prevOpMode;
	}
}
