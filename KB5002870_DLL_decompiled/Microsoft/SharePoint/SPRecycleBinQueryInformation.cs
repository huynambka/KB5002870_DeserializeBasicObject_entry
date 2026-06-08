using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RecycleBinQueryInformation", ServerTypeId = "{d525b376-6849-48db-b9d3-7a58f1b00bdf}", ValueObject = true)]
internal class SPRecycleBinQueryInformation
{
	private string m_pagingInfo;

	private int m_rowLimit;

	private bool m_isAscending;

	private SPRecycleBinOrderBy m_orderBy;

	private SPRecycleBinItemState m_itemState;

	private bool m_showOnlyMyItems;

	[ClientCallable]
	public string PagingInfo
	{
		get
		{
			return m_pagingInfo;
		}
		set
		{
			m_pagingInfo = value;
		}
	}

	[ClientCallable]
	public int RowLimit
	{
		get
		{
			return m_rowLimit;
		}
		set
		{
			m_rowLimit = value;
		}
	}

	[ClientCallable]
	public bool IsAscending
	{
		get
		{
			return m_isAscending;
		}
		set
		{
			m_isAscending = value;
		}
	}

	[ClientCallable]
	public SPRecycleBinOrderBy OrderBy
	{
		get
		{
			return m_orderBy;
		}
		set
		{
			m_orderBy = value;
		}
	}

	[ClientCallable]
	public SPRecycleBinItemState ItemState
	{
		get
		{
			return m_itemState;
		}
		set
		{
			m_itemState = value;
		}
	}

	[ClientCallable]
	public bool ShowOnlyMyItems
	{
		get
		{
			return m_showOnlyMyItems;
		}
		set
		{
			m_showOnlyMyItems = value;
		}
	}

	internal SPRecycleBinQueryInformation()
	{
		m_pagingInfo = null;
		m_orderBy = SPRecycleBinOrderBy.Min;
		m_rowLimit = 50;
		m_itemState = SPRecycleBinItemState.FirstStageRecycleBin;
		m_isAscending = true;
		m_showOnlyMyItems = true;
	}
}
