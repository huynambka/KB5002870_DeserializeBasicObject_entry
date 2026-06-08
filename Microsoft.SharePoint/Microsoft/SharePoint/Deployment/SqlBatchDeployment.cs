using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017D1 RID: 6097
	internal abstract class SqlBatchDeployment
	{
		// Token: 0x0600FD03 RID: 64771 RVA: 0x006393F3 File Offset: 0x006375F3
		public SqlBatchDeployment(SPSite site, bool isComplexElement, int batchSize)
		{
			this.m_Site = site;
			this.m_IsComplexElement = isComplexElement;
			this.m_BatchSize = batchSize;
			if (this.IsComplexElement)
			{
				this.m_BatchSize = 1;
			}
		}

		// Token: 0x17004DAC RID: 19884
		// (get) Token: 0x0600FD04 RID: 64772 RVA: 0x0063941F File Offset: 0x0063761F
		public SPSite Site
		{
			get
			{
				return this.m_Site;
			}
		}

		// Token: 0x17004DAD RID: 19885
		// (get) Token: 0x0600FD05 RID: 64773 RVA: 0x00639427 File Offset: 0x00637627
		public bool IsComplexElement
		{
			get
			{
				return this.m_IsComplexElement;
			}
		}

		// Token: 0x17004DAE RID: 19886
		// (get) Token: 0x0600FD06 RID: 64774 RVA: 0x0063942F File Offset: 0x0063762F
		public int BatchSize
		{
			get
			{
				return this.m_BatchSize;
			}
		}

		// Token: 0x0600FD07 RID: 64775 RVA: 0x00639437 File Offset: 0x00637637
		public virtual bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			return settings.IncludeSecurity == SPIncludeSecurity.All || settings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		}

		// Token: 0x04009BC0 RID: 39872
		private SPSite m_Site;

		// Token: 0x04009BC1 RID: 39873
		private int m_BatchSize;

		// Token: 0x04009BC2 RID: 39874
		private bool m_IsComplexElement;
	}
}
