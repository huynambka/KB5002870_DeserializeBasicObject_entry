using System.Runtime.InteropServices;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

[ClassInterface(ClassInterfaceType.None)]
internal class SPListItemSqlClient : SPSqlClient, IListItemSqlClient, ISqlClient
{
	private uint m_uiRowLimit = 2147483647u;

	private SPListItemRowset m_rowset;

	internal SPListItemRowset Rowset
	{
		get
		{
			if (m_rowset == null)
			{
				m_rowset = (SPListItemRowset)AdvanceRowset();
			}
			return m_rowset;
		}
	}

	public SPListItemSqlClient(uint uiRowLimit)
	{
		m_uiRowLimit = uiRowLimit;
		m_bChunkResults = false;
	}

	protected override SPRowset CreateNewRowset()
	{
		return new SPListItemRowset(m_uiRowLimit);
	}

	public override void Reset()
	{
		m_rowset = null;
		base.Reset();
	}

	public void AddProjectedColumn(uint colIndex)
	{
		Rowset.ProjectedColumns.Add((int)colIndex);
	}

	public void AddLookupColumn(uint colIndex)
	{
		Rowset.LookupColumns.Add((int)colIndex);
	}

	public void AddUrlColumn(uint colIndex)
	{
		Rowset.UrlColumns.Add((int)colIndex);
	}
}
