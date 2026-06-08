namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectGroupDirect : QueryObjectGroupBase
{
	private string m_fieldName;

	private QueryObjectSource m_source;

	internal QueryObjectSource Source => m_source;

	internal string Name => m_fieldName;

	internal QueryObjectGroupDirect(QueryObjectSource source, string name)
	{
		m_source = source;
		m_fieldName = name;
	}
}
