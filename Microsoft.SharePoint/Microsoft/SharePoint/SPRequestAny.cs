using System;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x020015F0 RID: 5616
	internal sealed class SPRequestAny : IDisposable
	{
		// Token: 0x170045FD RID: 17917
		// (get) Token: 0x0600E51D RID: 58653 RVA: 0x005A0373 File Offset: 0x0059E573
		// (set) Token: 0x0600E51E RID: 58654 RVA: 0x005A037B File Offset: 0x0059E57B
		private bool ShouldDispose { get; set; }

		// Token: 0x170045FE RID: 17918
		// (get) Token: 0x0600E51F RID: 58655 RVA: 0x005A0384 File Offset: 0x0059E584
		// (set) Token: 0x0600E520 RID: 58656 RVA: 0x005A038C File Offset: 0x0059E58C
		public SPRequest Request { get; set; }

		// Token: 0x0600E521 RID: 58657 RVA: 0x005A0395 File Offset: 0x0059E595
		public SPRequestAny(SPRequest request, bool dispose)
		{
			this.ShouldDispose = dispose;
			this.Request = request;
		}

		// Token: 0x0600E522 RID: 58658 RVA: 0x005A03AB File Offset: 0x0059E5AB
		public void Dispose()
		{
			if (this.ShouldDispose && this.Request != null)
			{
				this.Request.Dispose();
				this.Request = null;
			}
			GC.SuppressFinalize(this);
		}
	}
}
