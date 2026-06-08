using System;
using System.Collections.Generic;
using AbsBlobStore;
using Cobalt;

namespace Microsoft.SharePoint
{
	// Token: 0x02001460 RID: 5216
	internal class CobaltOutput
	{
		// Token: 0x17004012 RID: 16402
		// (get) Token: 0x0600D23F RID: 53823 RVA: 0x00537CDB File Offset: 0x00535EDB
		// (set) Token: 0x0600D240 RID: 53824 RVA: 0x00537CE3 File Offset: 0x00535EE3
		public List<HostBlobStore.Blob> NewBlobs { get; private set; }

		// Token: 0x17004013 RID: 16403
		// (get) Token: 0x0600D241 RID: 53825 RVA: 0x00537CEC File Offset: 0x00535EEC
		// (set) Token: 0x0600D242 RID: 53826 RVA: 0x00537CF4 File Offset: 0x00535EF4
		public List<ulong> DeleteBlobs { get; private set; }

		// Token: 0x17004014 RID: 16404
		// (get) Token: 0x0600D243 RID: 53827 RVA: 0x00537CFD File Offset: 0x00535EFD
		// (set) Token: 0x0600D244 RID: 53828 RVA: 0x00537D05 File Offset: 0x00535F05
		public Dictionary<ulong, AbsBlobInfo> BlobsWrittenToAzure { get; set; }

		// Token: 0x17004015 RID: 16405
		// (get) Token: 0x0600D245 RID: 53829 RVA: 0x00537D0E File Offset: 0x00535F0E
		// (set) Token: 0x0600D246 RID: 53830 RVA: 0x00537D16 File Offset: 0x00535F16
		public IEnumerable<ulong> BlobsToMoveFromContentAlloc { get; private set; }

		// Token: 0x17004016 RID: 16406
		// (get) Token: 0x0600D247 RID: 53831 RVA: 0x00537D1F File Offset: 0x00535F1F
		// (set) Token: 0x0600D248 RID: 53832 RVA: 0x00537D27 File Offset: 0x00535F27
		public ulong BsnLast { get; private set; }

		// Token: 0x17004017 RID: 16407
		// (get) Token: 0x0600D249 RID: 53833 RVA: 0x00537D30 File Offset: 0x00535F30
		// (set) Token: 0x0600D24A RID: 53834 RVA: 0x00537D38 File Offset: 0x00535F38
		public CobaltFilePartition.Schema FileSchema { get; private set; }

		// Token: 0x17004018 RID: 16408
		// (get) Token: 0x0600D24B RID: 53835 RVA: 0x00537D41 File Offset: 0x00535F41
		// (set) Token: 0x0600D24C RID: 53836 RVA: 0x00537D49 File Offset: 0x00535F49
		public SPFileStreamSchema CellSchema { get; private set; }

		// Token: 0x17004019 RID: 16409
		// (get) Token: 0x0600D24D RID: 53837 RVA: 0x00537D52 File Offset: 0x00535F52
		// (set) Token: 0x0600D24E RID: 53838 RVA: 0x00537D5A File Offset: 0x00535F5A
		public HostBlobStoreSchema BlobStoreSchema { get; private set; }

		// Token: 0x1700401A RID: 16410
		// (get) Token: 0x0600D24F RID: 53839 RVA: 0x00537D63 File Offset: 0x00535F63
		// (set) Token: 0x0600D250 RID: 53840 RVA: 0x00537D6B File Offset: 0x00535F6B
		public bool DeleteAllExistingState { get; private set; }

		// Token: 0x1700401B RID: 16411
		// (get) Token: 0x0600D251 RID: 53841 RVA: 0x00537D74 File Offset: 0x00535F74
		// (set) Token: 0x0600D252 RID: 53842 RVA: 0x00537D7C File Offset: 0x00535F7C
		public bool FinalMrtMoveToContentAlloc { get; private set; }

		// Token: 0x0600D253 RID: 53843 RVA: 0x00537D88 File Offset: 0x00535F88
		public CobaltOutput(CobaltFilePartition.Schema newFileSchema, SPFileStreamSchema newCellSchema, HostBlobStoreSchema newBlobStoreSchema, List<HostBlobStore.Blob> newBlobs, List<ulong> deleteBlobs, IEnumerable<ulong> moveBlobs, bool deleteAllExistingState, ulong bsnLast, bool finalMrtMoveToContentAlloc)
		{
			this.FileSchema = newFileSchema;
			this.CellSchema = newCellSchema;
			this.BlobStoreSchema = newBlobStoreSchema;
			this.NewBlobs = newBlobs;
			this.DeleteBlobs = deleteBlobs;
			this.DeleteAllExistingState = deleteAllExistingState;
			this.BsnLast = bsnLast;
			this.BlobsToMoveFromContentAlloc = moveBlobs;
			this.FinalMrtMoveToContentAlloc = finalMrtMoveToContentAlloc;
		}
	}
}
