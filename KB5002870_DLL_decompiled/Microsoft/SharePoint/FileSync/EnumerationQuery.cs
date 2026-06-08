namespace Microsoft.SharePoint.FileSync;

internal class EnumerationQuery : SyncQueryBase
{
	private SyncToken m_syncToken;

	public override QueryType QueryType
	{
		get
		{
			if (m_queryType == QueryType.NotSet)
			{
				if (m_syncToken == null)
				{
					m_queryType = QueryType.FullEnumerationQuery;
				}
				else
				{
					switch (m_syncToken.TokenType)
					{
					case SyncTokenFormat.SPChangeQuery:
						m_queryType = QueryType.ChangesQuery;
						break;
					case SyncTokenFormat.NoToken:
					case SyncTokenFormat.SPQuery:
						m_queryType = QueryType.FullEnumerationQuery;
						break;
					default:
						m_queryType = QueryType.UnsupportedSyncTokenEnumerationQuery;
						break;
					}
				}
			}
			return m_queryType;
		}
	}

	public override IPagingKnowledge PageKnowledge
	{
		get
		{
			if (m_pageKnowledge == null && m_syncToken != null)
			{
				PagingKnowledgeType pagingKnowledgeType = ((QueryType != QueryType.ChangesQuery) ? PagingKnowledgeType.SyncPaging : PagingKnowledgeType.ChangeLogPaging);
				m_pageKnowledge = m_syncToken.GetPageKnowledge(pagingKnowledgeType);
			}
			return m_pageKnowledge;
		}
		set
		{
			m_pageKnowledge = value;
		}
	}

	public override SyncKnowledge SyncKnowledge => m_syncToken.SyncKnowledge;

	public override ResyncSupportFlags ResyncSupport
	{
		get
		{
			ResyncSupportFlags resyncSupportFlags = ResyncSupportFlags.NonDeterministic;
			if (QueryType != QueryType.FullEnumerationQuery)
			{
				resyncSupportFlags |= ResyncSupportFlags.Deterministic;
			}
			return resyncSupportFlags;
		}
	}

	static EnumerationQuery()
	{
		QueryExecutor.RegisterQueryExecutor(QueryType.FullEnumerationQuery, new FullEnumerationQueryExecutor());
		QueryExecutor.RegisterQueryExecutor(QueryType.ChangesQuery, new SyncChangeQueryExecutor());
		QueryExecutor.RegisterQueryExecutor(QueryType.UnsupportedSyncTokenEnumerationQuery, new UnsupportedSyncTokenQueryExecutor());
	}

	public EnumerationQuery(SyncToken syncToken, ISyncView view, bool foldersOnly)
	{
		m_syncToken = syncToken;
		m_syncView = view;
		m_foldersOnly = foldersOnly;
	}

	protected EnumerationQuery(QueryType type, bool foldersOnly = false, SyncToken syncToken = null)
	{
		m_queryType = type;
		m_foldersOnly = foldersOnly;
		m_syncToken = syncToken;
	}
}
