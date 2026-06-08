using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class UpdateableHierarchicalView : HierarchicalDataSourceView, IDisposable
{
	private static readonly object EventUpdateableHierarchicalViewChanged = new object();

	private EventHandlerList _events;

	protected EventHandlerList Events
	{
		get
		{
			if (_events == null)
			{
				_events = new EventHandlerList();
			}
			return _events;
		}
	}

	public event EventHandler UpdateableHierarchicalViewChanged
	{
		add
		{
			Events.AddHandler(EventUpdateableHierarchicalViewChanged, value);
		}
		remove
		{
			Events.RemoveHandler(EventUpdateableHierarchicalViewChanged, value);
		}
	}

	protected virtual void OnUpdateableHierarchicalViewChanged(EventArgs e)
	{
		if (Events[EventUpdateableHierarchicalViewChanged] is EventHandler eventHandler)
		{
			eventHandler(this, e);
		}
	}

	public abstract void Delete(IOrderedDictionary values, XmlNamespaceManager manager);

	public abstract void Insert(IOrderedDictionary values, XmlNamespaceManager manager);

	public abstract void Update(IOrderedDictionary values, XmlNamespaceManager manager);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		if (_events != null)
		{
			_events.Dispose();
		}
	}
}
