using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200347D RID: 13437
	internal sealed class SyncRecordQuery : SyncQueryBase
	{
		// Token: 0x0601F5B3 RID: 128435 RVA: 0x00AC44CF File Offset: 0x00AC26CF
		static SyncRecordQuery()
		{
			QueryExecutor.RegisterQueryExecutor(QueryType.RecordQuery, new SyncRecordQueryExecutor());
			QueryExecutor.RegisterQueryExecutor(QueryType.FoldersOnly, new SyncRecordQueryExecutor());
		}

		// Token: 0x0601F5B4 RID: 128436 RVA: 0x00AC44E7 File Offset: 0x00AC26E7
		public SyncRecordQuery()
			: this(null, null, false)
		{
		}

		// Token: 0x0601F5B5 RID: 128437 RVA: 0x00AC44F2 File Offset: 0x00AC26F2
		public SyncRecordQuery(ISyncView view)
			: this(view, null, false)
		{
		}

		// Token: 0x0601F5B6 RID: 128438 RVA: 0x00AC44FD File Offset: 0x00AC26FD
		public SyncRecordQuery(ISyncResourcePointer resourcePtr)
			: this(null, resourcePtr, false)
		{
		}

		// Token: 0x0601F5B7 RID: 128439 RVA: 0x00AC4508 File Offset: 0x00AC2708
		public SyncRecordQuery(ISyncView view, ISyncResourcePointer resourcePtr, bool foldersOnly)
			: base(QueryType.RecordQuery, foldersOnly)
		{
			this.View = view;
			this.ResourcePointer = resourcePtr;
			this.PageKnowledge = null;
			this.Depth = 0;
			if (this.View == null)
			{
				this.View = SyncQueryBase.DefaultView;
			}
		}

		// Token: 0x1700A1BF RID: 41407
		// (get) Token: 0x0601F5B8 RID: 128440 RVA: 0x00AC4541 File Offset: 0x00AC2741
		// (set) Token: 0x0601F5B9 RID: 128441 RVA: 0x00AC4549 File Offset: 0x00AC2749
		public ISyncResourcePointer ResourcePointer { get; private set; }

		// Token: 0x1700A1C0 RID: 41408
		// (get) Token: 0x0601F5BA RID: 128442 RVA: 0x00AC4552 File Offset: 0x00AC2752
		// (set) Token: 0x0601F5BB RID: 128443 RVA: 0x00AC455A File Offset: 0x00AC275A
		public int StartItemIndex { get; set; }

		// Token: 0x1700A1C1 RID: 41409
		// (get) Token: 0x0601F5BC RID: 128444 RVA: 0x00AC4563 File Offset: 0x00AC2763
		// (set) Token: 0x0601F5BD RID: 128445 RVA: 0x00AC456B File Offset: 0x00AC276B
		public int Depth { get; set; }

		// Token: 0x1700A1C2 RID: 41410
		// (get) Token: 0x0601F5BE RID: 128446 RVA: 0x00AC4574 File Offset: 0x00AC2774
		public override ResyncSupportFlags ResyncSupport
		{
			get
			{
				return ResyncSupportFlags.None;
			}
		}

		// Token: 0x1700A1C3 RID: 41411
		// (get) Token: 0x0601F5BF RID: 128447 RVA: 0x00AC4577 File Offset: 0x00AC2777
		// (set) Token: 0x0601F5C0 RID: 128448 RVA: 0x00AC457F File Offset: 0x00AC277F
		public string ETagToMatch { get; set; }

		// Token: 0x1700A1C4 RID: 41412
		// (get) Token: 0x0601F5C1 RID: 128449 RVA: 0x00AC4588 File Offset: 0x00AC2788
		// (set) Token: 0x0601F5C2 RID: 128450 RVA: 0x00AC4590 File Offset: 0x00AC2790
		public bool ExcludeChildren { get; set; }

		// Token: 0x1700A1C5 RID: 41413
		// (get) Token: 0x0601F5C3 RID: 128451 RVA: 0x00AC4599 File Offset: 0x00AC2799
		// (set) Token: 0x0601F5C4 RID: 128452 RVA: 0x00AC45A1 File Offset: 0x00AC27A1
		public bool ForceRecalculateHash { get; set; }
	}
}
