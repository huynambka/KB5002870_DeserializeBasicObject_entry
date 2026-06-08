using System;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Gantt : Control, IPostBackEventHandler
{
	private IGantt _impl;

	private int _uiversion;

	public SPListItemCollection DataSourceItemCollection
	{
		set
		{
			_impl.DataSourceItemCollection = value;
		}
	}

	public DataTable DataSource
	{
		get
		{
			return _impl.DataSource;
		}
		set
		{
			_impl.DataSource = value;
		}
	}

	public SPList DataSourceList => _impl.DataSourceList;

	public bool RequiresData => _impl.RequiresData;

	public Gantt(string ID, SPList dataSourceList, SPView dataSourceView, GanttIntrinsicFields fields)
	{
		_uiversion = SPContext.GetContext(Context).Web.UIVersion;
		if (_uiversion > 3)
		{
			GanttV4 child = (GanttV4)(_impl = new GanttV4(ID, dataSourceList, dataSourceView, fields));
			Controls.Add(child);
		}
		else
		{
			GanttV3 child2 = (GanttV3)(_impl = new GanttV3(ID, dataSourceList, dataSourceView, fields.Title, fields.StartDate, fields.EndDate, fields.PercentComplete));
			Controls.Add(child2);
		}
	}

	public Gantt(string ID, SPList dataSourceList, SPView dataSourceView, string taskTitleColumnName, string startDateColumnName, string finishDateColumnName, string percentCompleteColumnName)
		: this(ID, dataSourceList, dataSourceView, new GanttIntrinsicFields
		{
			Title = taskTitleColumnName,
			StartDate = startDateColumnName,
			EndDate = finishDateColumnName,
			PercentComplete = percentCompleteColumnName
		})
	{
	}

	private void RegisterV4Flag()
	{
		if (SPContext.GetContext(Context).Web.UIVersion > 3 && Page != null)
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(Gantt), "v4flag", "var _fV4UI = true;");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		RegisterV4Flag();
	}

	[Obsolete("This function has been deprecated.  The v4 version of the Gantt control uses AJAX instead of postbacks for data changes.")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (_uiversion > 3)
		{
			((GanttV3)_impl).RaisePostBackEvent(eventArgument);
		}
	}

	[Obsolete("This function is no longer needed in the v4 version of the Gantt control.")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected bool IsWorkingDay(DayOfWeek day)
	{
		if (_uiversion <= 3)
		{
			return ((GanttV3)_impl).IsWorkingDay(day);
		}
		return false;
	}
}
