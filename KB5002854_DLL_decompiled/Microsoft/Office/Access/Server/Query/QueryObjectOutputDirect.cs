namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectOutputDirect : QueryObjectOutputBase
{
	private QueryObjectSourceField m_sourceField;

	private string m_idColumn;

	internal QueryObjectSourceField SourceField
	{
		get
		{
			return m_sourceField;
		}
		set
		{
			m_sourceField = value;
		}
	}

	internal string IdColumn
	{
		get
		{
			return m_idColumn;
		}
		set
		{
			m_idColumn = value;
		}
	}

	protected override string UnaliasedDisplayName => m_sourceField.DisplayName;

	protected override string UnaliasedQualifiedName => m_sourceField.QualifiedName;

	internal QueryObjectOutputDirect(QueryObjectSourceField sourceField, string alias, bool hidden)
		: base(alias, hidden)
	{
		m_sourceField = sourceField;
	}
}
