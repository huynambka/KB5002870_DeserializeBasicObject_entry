namespace Microsoft.Office.Access.Server.Query;

internal abstract class QueryObjectOutputBase : QueryObjectElement
{
	private string m_alias;

	private bool m_hidden;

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

	internal string DisplayName => m_alias ?? UnaliasedDisplayName;

	internal string QualifiedName => m_alias ?? UnaliasedQualifiedName;

	internal bool Hidden => m_hidden;

	internal bool IsExplicitlyAliased => m_alias != null;

	protected abstract string UnaliasedDisplayName { get; }

	protected abstract string UnaliasedQualifiedName { get; }

	protected QueryObjectOutputBase(string alias, bool hidden)
	{
		m_alias = alias;
		m_hidden = hidden;
	}
}
