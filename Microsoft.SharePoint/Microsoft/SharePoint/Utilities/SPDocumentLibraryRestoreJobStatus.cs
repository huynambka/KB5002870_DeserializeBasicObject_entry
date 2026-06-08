using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200212D RID: 8493
	internal class SPDocumentLibraryRestoreJobStatus
	{
		// Token: 0x170063F9 RID: 25593
		// (get) Token: 0x06014D5C RID: 85340 RVA: 0x00808B5E File Offset: 0x00806D5E
		// (set) Token: 0x06014D5D RID: 85341 RVA: 0x00808B66 File Offset: 0x00806D66
		public double Percentage { get; private set; }

		// Token: 0x170063FA RID: 25594
		// (get) Token: 0x06014D5E RID: 85342 RVA: 0x00808B6F File Offset: 0x00806D6F
		// (set) Token: 0x06014D5F RID: 85343 RVA: 0x00808B77 File Offset: 0x00806D77
		public SPDocumentLibraryRestoreWorkItemState Status { get; private set; }

		// Token: 0x06014D60 RID: 85344 RVA: 0x00808B80 File Offset: 0x00806D80
		public SPDocumentLibraryRestoreJobStatus(double currentPercentage, SPDocumentLibraryRestoreWorkItemState currentStatus)
		{
			this.Percentage = currentPercentage;
			this.Status = currentStatus;
		}
	}
}
