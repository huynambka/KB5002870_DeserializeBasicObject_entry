using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.ApplicationPages;

[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TimeBound : ITimeBound
{
	private TimeControl m_start;

	private TimeControl m_end;

	public bool Enabled
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			GroupBoardUtility.Assert(m_start.Enabled == m_end.Enabled);
			return m_start.Enabled;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_start.Enabled = value;
			m_end.Enabled = value;
		}
	}

	public TimeBound(TimeControl start, TimeControl end)
	{
		m_start = start;
		m_end = end;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void SetBound(DateTime start, DateTime end)
	{
		m_start.SelectedDate = start;
		m_end.SelectedDate = end;
	}
}
