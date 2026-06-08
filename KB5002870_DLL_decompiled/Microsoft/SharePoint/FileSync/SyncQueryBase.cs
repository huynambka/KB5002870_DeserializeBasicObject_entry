namespace Microsoft.SharePoint.FileSync;

internal abstract class SyncQueryBase : ISyncQuery
{
	protected QueryType m_queryType;

	protected IPagingKnowledge m_pageKnowledge;

	protected ISyncView m_syncView;

	protected bool m_foldersOnly;

	public static ISyncView DefaultView => DefaultSyncView.Instance;

	public virtual QueryType QueryType
	{
		get
		{
			if (m_queryType == QueryType.NotSet)
			{
				throw new SyncBadRequestException(500);
			}
			return m_queryType;
		}
	}

	public virtual IPagingKnowledge PageKnowledge
	{
		get
		{
			return m_pageKnowledge;
		}
		set
		{
			m_pageKnowledge = value;
		}
	}

	public virtual ISyncView View
	{
		get
		{
			return m_syncView;
		}
		set
		{
			m_syncView = value;
		}
	}

	public virtual bool FoldersOnly
	{
		get
		{
			return m_foldersOnly;
		}
		set
		{
			m_foldersOnly = value;
		}
	}

	public abstract ResyncSupportFlags ResyncSupport { get; }

	public virtual SyncKnowledge SyncKnowledge => SyncKnowledge.Empty;

	protected SyncQueryBase()
		: this(QueryType.NotSet)
	{
	}

	protected SyncQueryBase(QueryType queryType, bool foldersOnly = false)
	{
		m_queryType = queryType;
		m_foldersOnly = foldersOnly;
	}
}
