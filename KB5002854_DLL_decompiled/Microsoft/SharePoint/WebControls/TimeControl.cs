using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TimeControl : WebControl, INamingContainer
{
	private DropDownList m_hoursList;

	private DropDownList m_minutesList;

	private TimeSource m_timeSource;

	protected DropDownList HoursList
	{
		get
		{
			return m_hoursList;
		}
		set
		{
			m_hoursList = value;
		}
	}

	protected DropDownList MinutesList
	{
		get
		{
			return m_minutesList;
		}
		set
		{
			m_minutesList = value;
		}
	}

	internal TimeSource TimeSource
	{
		get
		{
			if (m_timeSource == null)
			{
				m_timeSource = new TimeSource();
			}
			return m_timeSource;
		}
	}

	public int Hour
	{
		get
		{
			EnsureChildControls();
			return m_hoursList.SelectedIndex;
		}
		set
		{
			EnsureChildControls();
			m_hoursList.SelectedIndex = value;
		}
	}

	public int Minute
	{
		get
		{
			EnsureChildControls();
			return m_minutesList.SelectedIndex * 5;
		}
		set
		{
			EnsureChildControls();
			m_minutesList.SelectedIndex = value / 5;
		}
	}

	public DateTime SelectedDate
	{
		get
		{
			EnsureChildControls();
			return new DateTime(2006, 1, 1, Hour, Minute, 0);
		}
		set
		{
			EnsureChildControls();
			Hour = value.Hour;
			Minute = value.Minute;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		m_hoursList = new DropDownList();
		m_minutesList = new DropDownList();
		m_hoursList.DataSource = TimeSource.Hours;
		m_hoursList.DataTextFormatString = "{0}:";
		m_minutesList.DataSource = TimeSource.Minutes;
		m_hoursList.DataBind();
		m_minutesList.DataBind();
		tableCell.Controls.Add(m_hoursList);
		tableCell2.Controls.Add(m_minutesList);
		tableRow.Cells.Add(tableCell);
		tableRow.Cells.Add(tableCell2);
		table.Rows.Add(tableRow);
		Controls.Add(table);
	}
}
