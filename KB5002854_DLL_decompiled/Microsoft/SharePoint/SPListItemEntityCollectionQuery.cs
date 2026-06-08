using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

internal class SPListItemEntityCollectionQuery
{
	private SPListItemCollection m_items;

	private SPListItemEntityCollectionCamlQueryBuilder m_camlQueryBuilder;

	internal SPListItemEntityCollectionCamlQueryBuilder CamlQueryBuilder => m_camlQueryBuilder;

	internal SPListItemCollection Items => m_items;

	public SPListItemEntityCollectionQuery(SPList list, RESTfulQuery restQuery, int? itemId)
	{
		m_camlQueryBuilder = new SPListItemEntityCollectionCamlQueryBuilder(list, restQuery, itemId);
		SPQuery camlQuery = m_camlQueryBuilder.CamlQuery;
		m_items = list.GetItems(camlQuery);
		m_items.EntitySetQuery = this;
	}
}
