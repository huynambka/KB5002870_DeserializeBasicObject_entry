using System;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectOrder : QueryObjectElement
{
	private QueryObjectSourceField m_field;

	private bool m_ascending;

	internal QueryObjectSourceField Field => m_field;

	internal bool Ascending => m_ascending;

	internal QueryObjectOrder(QueryObjectSourceField field, bool ascending)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		m_field = field;
		m_ascending = ascending;
	}
}
