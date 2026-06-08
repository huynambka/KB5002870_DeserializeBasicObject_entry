using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003465 RID: 13413
	internal class CobaltInformation
	{
		// Token: 0x0601F481 RID: 128129 RVA: 0x00AC0F87 File Offset: 0x00ABF187
		public CobaltInformation()
			: this(false, false)
		{
		}

		// Token: 0x0601F482 RID: 128130 RVA: 0x00AC0F91 File Offset: 0x00ABF191
		public CobaltInformation(bool initialUploadCompleted, bool partialUploadInProgress)
		{
			this.InitialUploadCompleted = initialUploadCompleted;
			this.PartialUploadInProgress = partialUploadInProgress;
		}

		// Token: 0x1700A14C RID: 41292
		// (get) Token: 0x0601F483 RID: 128131 RVA: 0x00AC0FA7 File Offset: 0x00ABF1A7
		// (set) Token: 0x0601F484 RID: 128132 RVA: 0x00AC0FAF File Offset: 0x00ABF1AF
		public bool InitialUploadCompleted { get; private set; }

		// Token: 0x1700A14D RID: 41293
		// (get) Token: 0x0601F485 RID: 128133 RVA: 0x00AC0FB8 File Offset: 0x00ABF1B8
		// (set) Token: 0x0601F486 RID: 128134 RVA: 0x00AC0FC0 File Offset: 0x00ABF1C0
		public bool PartialUploadInProgress { get; private set; }
	}
}
