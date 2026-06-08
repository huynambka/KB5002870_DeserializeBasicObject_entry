using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ScheduleData : IDataSource
{
	private EventHandlerList _Events = new EventHandlerList();

	private SchedulePart _owner;

	private static readonly object _DataSourceChanged = new object();

	public SchedulePart Owner => _owner;

	public event EventHandler DataSourceChanged
	{
		add
		{
			_Events.AddHandler(_DataSourceChanged, value);
		}
		remove
		{
			_Events.RemoveHandler(_DataSourceChanged, value);
		}
	}

	public ScheduleData(SchedulePart owner)
	{
		_owner = owner;
	}

	public DataSourceView GetView(string viewName)
	{
		return new ScheduleDataView(this, viewName);
	}

	public ICollection GetViewNames()
	{
		return new string[3] { "month", "week", "day" };
	}
}
