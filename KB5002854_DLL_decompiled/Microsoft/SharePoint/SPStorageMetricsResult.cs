using System.Collections.Generic;
using System.Data;

namespace Microsoft.SharePoint;

internal class SPStorageMetricsResult
{
	protected string m_rootUrl;

	protected DataTable m_items;

	protected Dictionary<string, string> m_displayNames;

	protected SPStorageMetricsItem m_parent;

	protected SPStorageMetricsItemCollection m_children;

	internal string RootUrl => m_rootUrl;

	internal DataTable Items => m_items;

	internal Dictionary<string, string> DisplayNames => m_displayNames;

	internal SPStorageMetricsItem Parent => m_parent;

	internal SPStorageMetricsItemCollection Children => m_children;

	internal SPStorageMetricsResult(string rootUrl, DataTable items, Dictionary<string, string> displayNames)
	{
		m_rootUrl = rootUrl;
		m_items = items;
		m_displayNames = displayNames;
		if (items.Rows.Count > 0)
		{
			m_parent = new SPStorageMetricsItem(0, this);
			m_children = new SPStorageMetricsItemCollection(items.Rows.Count - 1);
			for (int i = 1; i < items.Rows.Count; i++)
			{
				m_children.Add(new SPStorageMetricsItem(i, this));
			}
		}
	}
}
