using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SchedulePart : PWAPart
{
	private SPCalendarView _calendar;

	private DateTime _selectedDate;

	private object _datasource;

	private bool _bShowAssignments = true;

	private bool _bShowProjects;

	public object DataSource
	{
		get
		{
			return _datasource;
		}
		set
		{
			_datasource = value;
		}
	}

	public DateTime SelectedDate => _selectedDate;

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.User)]
	[Resources("WEBPARTS_MYSCHEDULE_SHOWASSN_LABEL", "WEBPARTS_PWATOOLPART_PROP_PANE_TITLE_TEXT", "WEBPARTS_MYSCHEDULE_SHOWASSN_ALT")]
	[WebBrowsable(true)]
	public bool ShowAssignments
	{
		get
		{
			return _bShowAssignments;
		}
		set
		{
			_bShowAssignments = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.User)]
	[Resources("WEBPARTS_MYSCHEDULE_SHOWPROJ_LABEL", "WEBPARTS_PWATOOLPART_PROP_PANE_TITLE_TEXT", "WEBPARTS_MYSCHEDULE_SHOWPROJ_ALT")]
	[WebBrowsable(true)]
	public bool ShowProjects
	{
		get
		{
			return _bShowProjects;
		}
		set
		{
			_bShowProjects = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnInit(EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		base.PWA_OnInit(e);
		_selectedDate = PJUtility.GetTodaysLocalDate();
		_calendar = new SPCalendarView();
		_calendar.RegionalSettings = PjContext.RegionalSettings;
		string viewType = SPUtility.GetViewType(((Control)(object)this).Context.Request);
		string selectedDate = SPUtility.GetSelectedDate(((Control)(object)this).Context.Request, SPControl.GetContextWeb(((Control)(object)this).Context));
		if (viewType != null)
		{
			_calendar.ViewType = viewType;
		}
		if (!string.IsNullOrEmpty(selectedDate))
		{
			_selectedDate = SPUtility.ParseDate(SPControl.GetContextWeb(((Control)(object)this).Context), selectedDate, (SPDateFormat)1, false);
			_calendar.SelectedDate = selectedDate;
		}
		((BaseDataBoundControl)(object)_calendar).DataSource = new ScheduleData(this);
		RibbonScriptManager.ManualInitRibbon(((Control)(object)this).Page, PjContext);
		((Control)(object)this).Controls.Add((Control)(object)_calendar);
	}

	public PJContext GetContext()
	{
		return PjContext;
	}
}
