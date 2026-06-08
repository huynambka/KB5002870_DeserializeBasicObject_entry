using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001463 RID: 5219
	internal class CobaltStreamRevokableContainer : IDisposable
	{
		// Token: 0x17004025 RID: 16421
		// (get) Token: 0x0600D288 RID: 53896 RVA: 0x00539142 File Offset: 0x00537342
		// (set) Token: 0x0600D289 RID: 53897 RVA: 0x0053914A File Offset: 0x0053734A
		public bool OwnsCobaltStream { get; private set; }

		// Token: 0x17004026 RID: 16422
		// (get) Token: 0x0600D28A RID: 53898 RVA: 0x00539153 File Offset: 0x00537353
		// (set) Token: 0x0600D28B RID: 53899 RVA: 0x0053915B File Offset: 0x0053735B
		public CobaltStream CobaltStream { get; private set; }

		// Token: 0x0600D28C RID: 53900 RVA: 0x00539164 File Offset: 0x00537364
		public CobaltStreamRevokableContainer(CobaltStream cobaltStream)
		{
			this.CobaltStream = cobaltStream;
			this.OwnsCobaltStream = true;
		}

		// Token: 0x0600D28D RID: 53901 RVA: 0x0053917A File Offset: 0x0053737A
		public void RevokeOwnership()
		{
			this.OwnsCobaltStream = false;
		}

		// Token: 0x0600D28E RID: 53902 RVA: 0x00539183 File Offset: 0x00537383
		public void Dispose()
		{
			if (!this.m_disposed && this.OwnsCobaltStream)
			{
				this.CobaltStream.Dispose();
			}
			this.m_disposed = true;
		}

		// Token: 0x040085CA RID: 34250
		private bool m_disposed;
	}
}
