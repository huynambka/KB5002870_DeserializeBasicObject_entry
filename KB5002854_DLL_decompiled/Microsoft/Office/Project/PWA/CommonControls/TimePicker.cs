using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TimePicker : Table
{
	internal const string TIME_AM = "AM";

	internal const string TIME_PM = "PM";

	protected HtmlSelect _hours;

	protected HtmlSelect _minutes;

	protected HtmlSelect _ampm;

	public int Hours
	{
		get
		{
			return int.Parse(_hours.Value, CultureInfo.InvariantCulture);
		}
		set
		{
			_hours.SelectedIndex = value - 1;
		}
	}

	public int Minutes
	{
		get
		{
			return int.Parse(_minutes.Value, CultureInfo.InvariantCulture);
		}
		set
		{
			_minutes.SelectedIndex = value;
		}
	}

	public bool IsAM
	{
		get
		{
			return _ampm.Value == "AM";
		}
		set
		{
			_ampm.Value = (value ? "AM" : "PM");
		}
	}

	public TimeSpan Time
	{
		get
		{
			return new TimeSpan(0, Hours % 12 + ((!IsAM) ? 12 : 0), Minutes, 0);
		}
		set
		{
			Minutes = value.Minutes;
			if (value.Hours > 12)
			{
				Hours = value.Hours - 12;
				IsAM = false;
			}
			else
			{
				Hours = ((value.Hours == 0) ? 12 : value.Hours);
				IsAM = value.Hours < 12;
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		InitializeControls();
	}

	private void InitializeControls()
	{
		_hours = new HtmlSelect();
		_minutes = new HtmlSelect();
		_ampm = new HtmlSelect();
		_hours.Attributes.Add("id", ID + "_hour");
		_hours.Attributes.Add("name", ID + "_hour");
		_hours.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_INTERVAL_HOURS_TEXT"));
		for (int i = 1; i < 13; i++)
		{
			ListItem listItem = new ListItem(i.ToString(CultureInfo.InvariantCulture), i.ToString(CultureInfo.InvariantCulture));
			listItem.Selected = i == 12;
			_hours.Items.Add(listItem);
		}
		_minutes.Attributes.Add("id", ID + "_minutes");
		_minutes.Attributes.Add("name", ID + "_minutes");
		_minutes.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_INTERVAL_MINUTES_TEXT"));
		for (int j = 0; j < 60; j++)
		{
			ListItem item = new ListItem((j < 10) ? ("0" + j.ToString(CultureInfo.InvariantCulture)) : j.ToString(CultureInfo.InvariantCulture), j.ToString(CultureInfo.InvariantCulture));
			_minutes.Items.Add(item);
		}
		_ampm.Attributes.Add("id", ID + "_ampm");
		_ampm.Attributes.Add("name", ID + "_ampm");
		_ampm.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_INTERVAL_AMPM_TEXT"));
		_ampm.Items.Add(new ListItem(PJUtility.GetLocalizedString("SHARED_TIME_AM_TEXT"), "AM"));
		_ampm.Items.Add(new ListItem(PJUtility.GetLocalizedString("SHARED_TIME_PM_TEXT"), "PM"));
		TableRow tableRow = new TableRow();
		Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		AddRtlAttrib(tableCell);
		tableCell.Controls.Add(_hours);
		tableRow.Cells.Add(tableCell);
		TableCell tableCell2 = new TableCell();
		AddRtlAttrib(tableCell2);
		tableCell2.Controls.Add(_minutes);
		tableRow.Cells.Add(tableCell2);
		TableCell tableCell3 = new TableCell();
		AddRtlAttrib(tableCell3);
		tableCell3.Controls.Add(_ampm);
		tableRow.Cells.Add(tableCell3);
	}

	private static void AddRtlAttrib(TableCell tc)
	{
		if (PJContext.Current.IsLanguageCultureRightToLeft)
		{
			tc.Attributes.Add("dir", "rtl");
		}
	}
}
