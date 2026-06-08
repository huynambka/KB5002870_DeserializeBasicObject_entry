using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x020010C8 RID: 4296
	internal class StoreConfig
	{
		// Token: 0x0600ACFF RID: 44287 RVA: 0x00458C5C File Offset: 0x00456E5C
		public StoreConfig(SPFarm farm, ConciseFileStateInfo conciseFileStateInfo, bool isForContent)
		{
			this.MaxSizePerPartition = long.MaxValue;
			this.SiteHasSiteKeyEnabled = conciseFileStateInfo.IsSiteKeyEnabled;
			SPContentDatabase spcontentDatabase = ((farm != null) ? (farm.GetObject(conciseFileStateInfo.ConciseFileInfo.ContentDatabaseId) as SPContentDatabase) : null);
			if (spcontentDatabase != null)
			{
				this.NeedRemoveRequestGuid = !spcontentDatabase.SupportsABSForDocStreams;
				this.MaxSizePerPartition = (long)spcontentDatabase.WebApplication.GetMaxFileSizeForExtensionInBytes(conciseFileStateInfo.FileType.Extension);
				this.SupportsDirectWriteToAzure = spcontentDatabase.SupportsDirectWriteToAzure;
				this.SupportsNonContentDirectWrite = spcontentDatabase.SupportsNonContentDirectWriteToAzure;
				this.EnableDirectWriteToAbs = spcontentDatabase.EnableDirectWriteToAbs;
				this.EnableNonContentDirectWrite = spcontentDatabase.EnableNonContentDirectWriteToAbs;
				this.EnableAbsLocationIdOnAbsWrite = spcontentDatabase.SupportsAbsDirectWriteWithAbsLocator;
				this.SupportsPreviewAlloc = spcontentDatabase.SupportsPreviewAlloc;
				this.SupportsNewSiteKeyNotification = spcontentDatabase.SupportsNewSiteKeyNotification;
			}
			if (!this.SupportsNewSiteKeyNotification && this.SiteHasSiteKeyEnabled)
			{
				this.SiteHasSiteKeyEnabled = SPFileStreamManager.ForceCheckSiteForSiteKeyEnabled(conciseFileStateInfo.ConciseFileInfo.SiteId);
			}
			bool flag = (isForContent ? (this.SupportsDirectWriteToAzure && this.EnableDirectWriteToAbs) : (this.SupportsNonContentDirectWrite && this.EnableNonContentDirectWrite));
			string text;
			this.DirectWriteToAzureEnabled = flag && SPFileStreamStore.IsDirectWriteToAzureEnabled(farm, conciseFileStateInfo.ConciseFileInfo.ContentDatabaseId, null, conciseFileStateInfo.Partition.SqlId, conciseFileStateInfo.FileType.Extension, out text);
		}

		// Token: 0x1700344D RID: 13389
		// (get) Token: 0x0600AD00 RID: 44288 RVA: 0x00458DC1 File Offset: 0x00456FC1
		// (set) Token: 0x0600AD01 RID: 44289 RVA: 0x00458DC9 File Offset: 0x00456FC9
		public long MaxSizePerPartition { get; private set; }

		// Token: 0x1700344E RID: 13390
		// (get) Token: 0x0600AD02 RID: 44290 RVA: 0x00458DD2 File Offset: 0x00456FD2
		// (set) Token: 0x0600AD03 RID: 44291 RVA: 0x00458DDA File Offset: 0x00456FDA
		public bool NeedRemoveRequestGuid { get; private set; }

		// Token: 0x1700344F RID: 13391
		// (get) Token: 0x0600AD04 RID: 44292 RVA: 0x00458DE3 File Offset: 0x00456FE3
		// (set) Token: 0x0600AD05 RID: 44293 RVA: 0x00458DEB File Offset: 0x00456FEB
		public bool SupportsDirectWriteToAzure { get; private set; }

		// Token: 0x17003450 RID: 13392
		// (get) Token: 0x0600AD06 RID: 44294 RVA: 0x00458DF4 File Offset: 0x00456FF4
		// (set) Token: 0x0600AD07 RID: 44295 RVA: 0x00458DFC File Offset: 0x00456FFC
		public bool SupportsNonContentDirectWrite { get; private set; }

		// Token: 0x17003451 RID: 13393
		// (get) Token: 0x0600AD08 RID: 44296 RVA: 0x00458E05 File Offset: 0x00457005
		// (set) Token: 0x0600AD09 RID: 44297 RVA: 0x00458E0D File Offset: 0x0045700D
		public bool EnableDirectWriteToAbs { get; private set; }

		// Token: 0x17003452 RID: 13394
		// (get) Token: 0x0600AD0A RID: 44298 RVA: 0x00458E16 File Offset: 0x00457016
		// (set) Token: 0x0600AD0B RID: 44299 RVA: 0x00458E1E File Offset: 0x0045701E
		public bool EnableNonContentDirectWrite { get; private set; }

		// Token: 0x17003453 RID: 13395
		// (get) Token: 0x0600AD0C RID: 44300 RVA: 0x00458E27 File Offset: 0x00457027
		// (set) Token: 0x0600AD0D RID: 44301 RVA: 0x00458E2F File Offset: 0x0045702F
		public bool EnableAbsLocationIdOnAbsWrite { get; private set; }

		// Token: 0x17003454 RID: 13396
		// (get) Token: 0x0600AD0E RID: 44302 RVA: 0x00458E38 File Offset: 0x00457038
		// (set) Token: 0x0600AD0F RID: 44303 RVA: 0x00458E40 File Offset: 0x00457040
		public bool SupportsPreviewAlloc { get; private set; }

		// Token: 0x17003455 RID: 13397
		// (get) Token: 0x0600AD10 RID: 44304 RVA: 0x00458E49 File Offset: 0x00457049
		// (set) Token: 0x0600AD11 RID: 44305 RVA: 0x00458E51 File Offset: 0x00457051
		public bool SupportsNewSiteKeyNotification { get; private set; }

		// Token: 0x17003456 RID: 13398
		// (get) Token: 0x0600AD12 RID: 44306 RVA: 0x00458E5A File Offset: 0x0045705A
		// (set) Token: 0x0600AD13 RID: 44307 RVA: 0x00458E62 File Offset: 0x00457062
		public bool SiteHasSiteKeyEnabled { get; private set; }

		// Token: 0x17003457 RID: 13399
		// (get) Token: 0x0600AD14 RID: 44308 RVA: 0x00458E6B File Offset: 0x0045706B
		// (set) Token: 0x0600AD15 RID: 44309 RVA: 0x00458E73 File Offset: 0x00457073
		public bool DirectWriteToAzureEnabled { get; private set; }
	}
}
