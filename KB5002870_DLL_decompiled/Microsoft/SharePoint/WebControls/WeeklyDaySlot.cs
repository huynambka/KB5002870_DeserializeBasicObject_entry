using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WeeklyDaySlot
{
	private int m_MaxCountItems;

	private Array m_ColumnItems;

	private bool m_SelectedDate;

	private bool m_WorkDay;

	public int MaxCountItems => m_MaxCountItems;

	public Array ColumnItems => m_ColumnItems;

	public bool IsSelectedDate => m_SelectedDate;

	public bool IsWorkDay => m_WorkDay;

	public WeeklyDaySlot(int maxCountItem, Array columnItems, bool isSelectedDate, bool isWorkDay)
	{
		m_MaxCountItems = maxCountItem;
		m_ColumnItems = columnItems;
		m_SelectedDate = isSelectedDate;
		m_WorkDay = isWorkDay;
	}
}
