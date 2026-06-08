using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200347E RID: 13438
	internal class EnumerationQuery : SyncQueryBase
	{
		// Token: 0x0601F5C5 RID: 128453 RVA: 0x00AC45AA File Offset: 0x00AC27AA
		static EnumerationQuery()
		{
			QueryExecutor.RegisterQueryExecutor(QueryType.FullEnumerationQuery, new FullEnumerationQueryExecutor());
			QueryExecutor.RegisterQueryExecutor(QueryType.ChangesQuery, new SyncChangeQueryExecutor());
			QueryExecutor.RegisterQueryExecutor(QueryType.UnsupportedSyncTokenEnumerationQuery, new UnsupportedSyncTokenQueryExecutor());
		}

		// Token: 0x1700A1C6 RID: 41414
		// (get) Token: 0x0601F5C6 RID: 128454 RVA: 0x00AC45D0 File Offset: 0x00AC27D0
		public override QueryType QueryType
		{
			get
			{
				if (this.m_queryType == QueryType.NotSet)
				{
					if (this.m_syncToken == null)
					{
						this.m_queryType = QueryType.FullEnumerationQuery;
					}
					else
					{
						switch (this.m_syncToken.TokenType)
						{
						case SyncTokenFormat.NoToken:
						case SyncTokenFormat.SPQuery:
							this.m_queryType = QueryType.FullEnumerationQuery;
							goto IL_0058;
						case SyncTokenFormat.SPChangeQuery:
							this.m_queryType = QueryType.ChangesQuery;
							goto IL_0058;
						}
						this.m_queryType = QueryType.UnsupportedSyncTokenEnumerationQuery;
					}
				}
				IL_0058:
				return this.m_queryType;
			}
		}

		// Token: 0x1700A1C7 RID: 41415
		// (get) Token: 0x0601F5C7 RID: 128455 RVA: 0x00AC463C File Offset: 0x00AC283C
		// (set) Token: 0x0601F5C8 RID: 128456 RVA: 0x00AC4680 File Offset: 0x00AC2880
		public override IPagingKnowledge PageKnowledge
		{
			get
			{
				if (this.m_pageKnowledge == null && this.m_syncToken != null)
				{
					PagingKnowledgeType pagingKnowledgeType;
					if (this.QueryType == QueryType.ChangesQuery)
					{
						pagingKnowledgeType = PagingKnowledgeType.ChangeLogPaging;
					}
					else
					{
						pagingKnowledgeType = PagingKnowledgeType.SyncPaging;
					}
					this.m_pageKnowledge = this.m_syncToken.GetPageKnowledge(pagingKnowledgeType);
				}
				return this.m_pageKnowledge;
			}
			set
			{
				this.m_pageKnowledge = value;
			}
		}

		// Token: 0x1700A1C8 RID: 41416
		// (get) Token: 0x0601F5C9 RID: 128457 RVA: 0x00AC4689 File Offset: 0x00AC2889
		public override SyncKnowledge SyncKnowledge
		{
			get
			{
				return this.m_syncToken.SyncKnowledge;
			}
		}

		// Token: 0x1700A1C9 RID: 41417
		// (get) Token: 0x0601F5CA RID: 128458 RVA: 0x00AC4698 File Offset: 0x00AC2898
		public override ResyncSupportFlags ResyncSupport
		{
			get
			{
				ResyncSupportFlags resyncSupportFlags = ResyncSupportFlags.NonDeterministic;
				if (this.QueryType != QueryType.FullEnumerationQuery)
				{
					resyncSupportFlags |= ResyncSupportFlags.Deterministic;
				}
				return resyncSupportFlags;
			}
		}

		// Token: 0x0601F5CB RID: 128459 RVA: 0x00AC46B5 File Offset: 0x00AC28B5
		public EnumerationQuery(SyncToken syncToken, ISyncView view, bool foldersOnly)
		{
			this.m_syncToken = syncToken;
			this.m_syncView = view;
			this.m_foldersOnly = foldersOnly;
		}

		// Token: 0x0601F5CC RID: 128460 RVA: 0x00AC46D2 File Offset: 0x00AC28D2
		protected EnumerationQuery(QueryType type, bool foldersOnly = false, SyncToken syncToken = null)
		{
			this.m_queryType = type;
			this.m_foldersOnly = foldersOnly;
			this.m_syncToken = syncToken;
		}

		// Token: 0x04019C3D RID: 105533
		private SyncToken m_syncToken;
	}
}
