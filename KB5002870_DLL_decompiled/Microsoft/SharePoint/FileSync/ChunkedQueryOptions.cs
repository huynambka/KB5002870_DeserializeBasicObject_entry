namespace Microsoft.SharePoint.FileSync;

internal class ChunkedQueryOptions
{
	private bool m_bRecursiveAll = true;

	private ISyncView m_syncView;

	private IPagingKnowledge m_pageKnowledge;

	public bool RecursiveAll
	{
		get
		{
			return m_bRecursiveAll;
		}
		set
		{
			m_bRecursiveAll = value;
		}
	}

	public bool ParsableFilesOnly { get; set; }

	public bool CanUseInternalPaging => m_pageKnowledge == null;

	public ChunkedQueryOptions(ISyncView view)
		: this(view, null)
	{
	}

	public ChunkedQueryOptions(ISyncView view, IPagingKnowledge pageKnowledge)
	{
		m_syncView = view;
		m_pageKnowledge = pageKnowledge;
	}

	public SPQuery GetSPQuery(string camlQuery, SPQuery.SPQueryOpt queryOpt, SPFolder folder)
	{
		SPQuery sPQuery = new SPQuery();
		if (m_bRecursiveAll)
		{
			sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
		}
		sPQuery.ViewFields = m_syncView.ViewFieldsXml;
		sPQuery.ViewFieldsOnly = SyncUtils.EnableViewFieldsOnly;
		sPQuery.Query = camlQuery;
		sPQuery.QueryOpt = queryOpt;
		sPQuery.QueryThrottleMode = SPQueryThrottleOption.Strict;
		sPQuery.Folder = folder;
		if (ParsableFilesOnly)
		{
			sPQuery.AllowIncrementalResults = true;
		}
		if (m_pageKnowledge != null)
		{
			m_pageKnowledge.AddPageKnowledgeToQuery(sPQuery);
		}
		return sPQuery;
	}

	internal void OnAfterQueryExecuted(SPListItemCollection itemCollection)
	{
		if (m_pageKnowledge != null)
		{
			m_pageKnowledge.ExtractPageKnowledgeFromResults(itemCollection);
		}
	}
}
