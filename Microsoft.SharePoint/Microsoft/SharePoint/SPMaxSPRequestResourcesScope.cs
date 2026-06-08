using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020015F1 RID: 5617
	public sealed class SPMaxSPRequestResourcesScope : IDisposable
	{
		// Token: 0x0600E523 RID: 58659 RVA: 0x005A03D5 File Offset: 0x0059E5D5
		public SPMaxSPRequestResourcesScope(int maxSPRequestResources)
		{
			this.m_previousValue = SPRequestManager.MaxSPRequestsInThread;
			SPRequestManager.MaxSPRequestsInThread = maxSPRequestResources;
		}

		// Token: 0x0600E524 RID: 58660 RVA: 0x005A03EE File Offset: 0x0059E5EE
		public void Dispose()
		{
			SPRequestManager.MaxSPRequestsInThread = this.m_previousValue;
		}

		// Token: 0x04009014 RID: 36884
		private int m_previousValue;
	}
}
