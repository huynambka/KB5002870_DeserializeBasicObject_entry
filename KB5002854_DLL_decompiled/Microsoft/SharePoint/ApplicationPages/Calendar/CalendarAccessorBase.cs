using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal abstract class CalendarAccessorBase : ICalendarAccessor
{
	private Guid m_id;

	private Dictionary<string, string> m_properties = new Dictionary<string, string>();

	public Guid Id => m_id;

	public string Title { get; set; }

	public string Description { get; set; }

	public string Color { get; set; }

	public string AccessorType { get; set; }

	public string LinkUrl { get; set; }

	public bool ShowAlways { get; set; }

	public Dictionary<string, string> Properties => m_properties;

	public CalendarAccessorBase(Guid id)
	{
		m_id = id;
	}

	public virtual void AfterLoad()
	{
	}

	public virtual void BeforeUpdate()
	{
	}

	public abstract IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string scope, Dictionary<string, string> entityInfo);

	public abstract string GetFormUrl();
}
