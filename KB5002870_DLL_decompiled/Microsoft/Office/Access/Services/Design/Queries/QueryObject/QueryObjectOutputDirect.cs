namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectOutputDirect : QueryObjectOutputBase
{
	private string m_fieldName;

	private QueryObjectSource m_source;

	private string m_alias;

	internal QueryObjectSource Source => m_source;

	internal string Name => m_fieldName;

	internal string Alias
	{
		get
		{
			return m_alias;
		}
		set
		{
			m_alias = value;
		}
	}

	internal override string DisplayName => m_alias ?? m_fieldName;

	internal string QualifiedName => QueryUtilities.QualifyField(m_source.DisplayName, Name);

	internal QueryObjectOutputDirect(QueryObjectSource source, string name, string alias)
	{
		m_source = source;
		m_fieldName = name;
		m_alias = alias;
	}
}
