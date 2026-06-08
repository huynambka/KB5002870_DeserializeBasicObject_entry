using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPRecycleBinQuery
{
	private SPRecycleBinItemCollectionPosition m_itemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;

	private SPRecycleBinOrderBy m_orderBy;

	private bool m_ascending = true;

	private int m_rowLimit = 50;

	private SPRecycleBinItemState m_itemState = SPRecycleBinItemState.FirstStageRecycleBin;

	private bool m_bShowOnlyMyItems = true;

	public SPRecycleBinItemCollectionPosition ItemCollectionPosition
	{
		get
		{
			return m_itemCollectionPosition;
		}
		set
		{
			m_itemCollectionPosition = value;
		}
	}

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

	public bool IsAscending
	{
		get
		{
			return m_ascending;
		}
		set
		{
			m_ascending = value;
		}
	}

	public int RowLimit
	{
		get
		{
			return m_rowLimit;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentException("value");
			}
			m_rowLimit = value;
		}
	}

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

	internal bool ShowOnlyMyItems
	{
		get
		{
			return m_bShowOnlyMyItems;
		}
		set
		{
			m_bShowOnlyMyItems = value;
		}
	}

	internal static SPRecycleBinQuery FromRecycleBinQueryInformation(SPRecycleBinQueryInformation queryInfo)
	{
		if (queryInfo == null)
		{
			return null;
		}
		SPRecycleBinQuery sPRecycleBinQuery = new SPRecycleBinQuery();
		if (string.IsNullOrEmpty(queryInfo.PagingInfo))
		{
			sPRecycleBinQuery.ItemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;
		}
		else
		{
			sPRecycleBinQuery.ItemCollectionPosition = new SPRecycleBinItemCollectionPosition(queryInfo.PagingInfo);
		}
		sPRecycleBinQuery.OrderBy = queryInfo.OrderBy;
		sPRecycleBinQuery.RowLimit = queryInfo.RowLimit;
		sPRecycleBinQuery.ItemState = queryInfo.ItemState;
		sPRecycleBinQuery.IsAscending = queryInfo.IsAscending;
		sPRecycleBinQuery.ShowOnlyMyItems = queryInfo.ShowOnlyMyItems;
		return sPRecycleBinQuery;
	}
}
