namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal abstract class QueryObjectJoinTreeNode
{
	private QueryObjectJoin m_parent;

	internal QueryObjectJoin Parent
	{
		get
		{
			return m_parent;
		}
		set
		{
			m_parent = value;
		}
	}

	internal QueryObjectJoinTreeNode(QueryObjectJoin parent)
	{
		m_parent = parent;
	}
}
