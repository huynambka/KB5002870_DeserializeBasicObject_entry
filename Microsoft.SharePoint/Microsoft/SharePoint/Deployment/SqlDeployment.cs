using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017D7 RID: 6103
	internal abstract class SqlDeployment
	{
		// Token: 0x0600FD1D RID: 64797 RVA: 0x00639BF9 File Offset: 0x00637DF9
		public SqlDeployment(SPSite site)
		{
			this.m_Site = site;
		}

		// Token: 0x17004DB2 RID: 19890
		// (get) Token: 0x0600FD1E RID: 64798 RVA: 0x00639C08 File Offset: 0x00637E08
		public SPSite Site
		{
			get
			{
				return this.m_Site;
			}
		}

		// Token: 0x0600FD1F RID: 64799
		public abstract void Run();

		// Token: 0x0600FD20 RID: 64800 RVA: 0x00639C10 File Offset: 0x00637E10
		public virtual bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			return settings.IncludeSecurity == SPIncludeSecurity.All || settings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		}

		// Token: 0x04009BDB RID: 39899
		private SPSite m_Site;
	}
}
