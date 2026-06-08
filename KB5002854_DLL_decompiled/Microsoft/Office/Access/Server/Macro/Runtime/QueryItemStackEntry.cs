using System.Data;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

internal class QueryItemStackEntry : ItemStackEntryBase
{
	private QueryProcessor m_queryProcessor;

	private string m_query;

	private DataTable m_table;

	private IObjectMetaData m_metadata;

	internal bool ReturnedRows => m_table.Rows.Count > 0;

	public QueryItemStackEntry(SPWeb web, string query, string alias, string whereCondition)
		: base(web.Locale, alias)
	{
		MSysAso msysAso = new MSysAso(web);
		m_query = query;
		m_queryProcessor = new QueryProcessor(web, msysAso);
		ISchemaProvider schemaProvider = new QueryManager(web, msysAso);
		m_metadata = schemaProvider.GetMetaData(query, AccessServerObjectType.Unknown);
		m_table = m_queryProcessor.GetData(m_query, whereCondition);
	}

	internal override bool TryGetFieldValue(SPWeb web, string fieldName, out object result)
	{
		SchemaField schemaField = m_metadata.Fields.FindByDisplayName(fieldName);
		result = null;
		if (schemaField == null)
		{
			return false;
		}
		ItemStackEntryBase.EnsureValidFieldReference(schemaField);
		if (m_table.Rows.Count == 0)
		{
			result = null;
		}
		else
		{
			result = ItemStackEntryBase.AdjustQueryResultValue(schemaField, m_table.Rows[0][schemaField.DisplayName]);
		}
		return true;
	}
}
