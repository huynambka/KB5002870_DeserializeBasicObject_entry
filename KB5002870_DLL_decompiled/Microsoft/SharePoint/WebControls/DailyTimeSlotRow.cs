using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DailyTimeSlotRow
{
	private int m_CountItems;

	private ArrayList m_ColumnItems;

	public int CountItems
	{
		get
		{
			return m_CountItems;
		}
		set
		{
			m_CountItems = value;
		}
	}

	public ArrayList ColumnItems => m_ColumnItems;

	public DailyTimeSlotRow(int countItems, ArrayList columnItems)
	{
		m_CountItems = countItems;
		m_ColumnItems = columnItems;
	}
}
