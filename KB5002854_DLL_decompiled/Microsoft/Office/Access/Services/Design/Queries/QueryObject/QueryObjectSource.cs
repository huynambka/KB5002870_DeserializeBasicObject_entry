namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectSource : QueryObjectJoinTreeNode
{
	internal enum SourceJoinPosition : byte
	{
		None,
		Inner,
		Left,
		Right
	}

	private string m_name;

	private string m_namespace = "Access";

	private string m_alias;

	private bool m_isQuery;

	private SourceJoinPosition m_joinPosition;

	private QueryObjectParameters m_parameters;

	internal string Name => m_name;

	internal string Namespace
	{
		get
		{
			return m_namespace;
		}
		set
		{
			m_namespace = value;
		}
	}

	internal string Alias => m_alias;

	internal bool IsQuery => m_isQuery;

	internal string DisplayName => m_alias ?? m_name;

	internal QueryObjectParameters Parameters
	{
		get
		{
			return m_parameters;
		}
		set
		{
			m_parameters = value;
		}
	}

	internal SourceJoinPosition JoinPosition
	{
		get
		{
			return m_joinPosition;
		}
		set
		{
			m_joinPosition = value;
		}
	}

	internal QueryObjectSource(string name, string alias, bool isQuery, QueryObjectParameters parameters, QueryObjectJoin parent)
		: base(parent)
	{
		m_name = name;
		m_alias = alias;
		m_parameters = parameters;
		m_isQuery = isQuery;
		m_joinPosition = SourceJoinPosition.None;
	}
}
