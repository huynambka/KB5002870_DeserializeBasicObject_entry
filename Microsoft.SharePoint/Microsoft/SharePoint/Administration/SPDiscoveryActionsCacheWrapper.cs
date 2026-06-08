using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008E5 RID: 2277
	internal sealed class SPDiscoveryActionsCacheWrapper : IDisposable
	{
		// Token: 0x17001A59 RID: 6745
		// (get) Token: 0x06005E16 RID: 24086 RVA: 0x002CD9E8 File Offset: 0x002CBBE8
		// (set) Token: 0x06005E17 RID: 24087 RVA: 0x002CD9F0 File Offset: 0x002CBBF0
		internal bool ShouldInvalidateCache { get; set; }

		// Token: 0x06005E18 RID: 24088 RVA: 0x002CD9F9 File Offset: 0x002CBBF9
		internal SPDiscoveryActionsCacheWrapper(SPFileUrlRedirectManager spFileUrlRedirectManager)
		{
			if (spFileUrlRedirectManager == null)
			{
				return;
			}
			this._spFileUrlRedirectManager = spFileUrlRedirectManager;
			this.ShouldInvalidateCache = true;
			int count = this._spFileUrlRedirectManager.DiscoveryServerToActionsMap.Count;
		}

		// Token: 0x06005E19 RID: 24089 RVA: 0x002CDA2A File Offset: 0x002CBC2A
		public void Dispose()
		{
			if (this._spFileUrlRedirectManager == null)
			{
				return;
			}
			if (this.ShouldInvalidateCache)
			{
				this._spFileUrlRedirectManager.InvalidateCachedActions();
			}
			this._spFileUrlRedirectManager = null;
		}

		// Token: 0x040038BA RID: 14522
		private SPFileUrlRedirectManager _spFileUrlRedirectManager;
	}
}
