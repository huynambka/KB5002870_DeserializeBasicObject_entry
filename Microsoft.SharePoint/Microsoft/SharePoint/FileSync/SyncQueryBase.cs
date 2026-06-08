using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200347C RID: 13436
	internal abstract class SyncQueryBase : ISyncQuery
	{
		// Token: 0x1700A1B8 RID: 41400
		// (get) Token: 0x0601F5A7 RID: 128423 RVA: 0x00AC4453 File Offset: 0x00AC2653
		public static ISyncView DefaultView
		{
			get
			{
				return DefaultSyncView.Instance;
			}
		}

		// Token: 0x0601F5A8 RID: 128424 RVA: 0x00AC445A File Offset: 0x00AC265A
		protected SyncQueryBase()
			: this(QueryType.NotSet, false)
		{
		}

		// Token: 0x0601F5A9 RID: 128425 RVA: 0x00AC4464 File Offset: 0x00AC2664
		protected SyncQueryBase(QueryType queryType, bool foldersOnly = false)
		{
			this.m_queryType = queryType;
			this.m_foldersOnly = foldersOnly;
		}

		// Token: 0x1700A1B9 RID: 41401
		// (get) Token: 0x0601F5AA RID: 128426 RVA: 0x00AC447A File Offset: 0x00AC267A
		public virtual QueryType QueryType
		{
			get
			{
				if (this.m_queryType == QueryType.NotSet)
				{
					throw new SyncBadRequestException(500);
				}
				return this.m_queryType;
			}
		}

		// Token: 0x1700A1BA RID: 41402
		// (get) Token: 0x0601F5AB RID: 128427 RVA: 0x00AC4495 File Offset: 0x00AC2695
		// (set) Token: 0x0601F5AC RID: 128428 RVA: 0x00AC449D File Offset: 0x00AC269D
		public virtual IPagingKnowledge PageKnowledge
		{
			get
			{
				return this.m_pageKnowledge;
			}
			set
			{
				this.m_pageKnowledge = value;
			}
		}

		// Token: 0x1700A1BB RID: 41403
		// (get) Token: 0x0601F5AD RID: 128429 RVA: 0x00AC44A6 File Offset: 0x00AC26A6
		// (set) Token: 0x0601F5AE RID: 128430 RVA: 0x00AC44AE File Offset: 0x00AC26AE
		public virtual ISyncView View
		{
			get
			{
				return this.m_syncView;
			}
			set
			{
				this.m_syncView = value;
			}
		}

		// Token: 0x1700A1BC RID: 41404
		// (get) Token: 0x0601F5AF RID: 128431 RVA: 0x00AC44B7 File Offset: 0x00AC26B7
		// (set) Token: 0x0601F5B0 RID: 128432 RVA: 0x00AC44BF File Offset: 0x00AC26BF
		public virtual bool FoldersOnly
		{
			get
			{
				return this.m_foldersOnly;
			}
			set
			{
				this.m_foldersOnly = value;
			}
		}

		// Token: 0x1700A1BD RID: 41405
		// (get) Token: 0x0601F5B1 RID: 128433
		public abstract ResyncSupportFlags ResyncSupport { get; }

		// Token: 0x1700A1BE RID: 41406
		// (get) Token: 0x0601F5B2 RID: 128434 RVA: 0x00AC44C8 File Offset: 0x00AC26C8
		public virtual SyncKnowledge SyncKnowledge
		{
			get
			{
				return SyncKnowledge.Empty;
			}
		}

		// Token: 0x04019C33 RID: 105523
		protected QueryType m_queryType;

		// Token: 0x04019C34 RID: 105524
		protected IPagingKnowledge m_pageKnowledge;

		// Token: 0x04019C35 RID: 105525
		protected ISyncView m_syncView;

		// Token: 0x04019C36 RID: 105526
		protected bool m_foldersOnly;
	}
}
