namespace Microsoft.SharePoint.Client;

public class ClientObjectQuery
{
	private ClientQuery m_query;

	private ClientQuery m_childItemQuery;

	private bool m_selectAll;

	public bool SelectAll => m_selectAll;

	public ClientQuery Query => m_query;

	public ClientQuery ChildItemQuery => m_childItemQuery;

	internal ClientObjectQuery(bool selectAll, ClientQuery query, ClientQuery childItemQuery)
	{
		m_selectAll = selectAll;
		m_query = query;
		m_childItemQuery = childItemQuery;
	}
}
