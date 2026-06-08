using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class UserDataSourceAccessor : CalendarListAccessor
{
	private IEnumerable<ISPCalendarItem> m_dataSource;

	public UserDataSourceAccessor(SPCalendarItemCollection dataSource, string displayFormUrl)
		: base(Guid.Empty)
	{
		base.FormUrl = displayFormUrl;
		m_dataSource = dataSource.Cast<ISPCalendarItem>();
	}

	public UserDataSourceAccessor(IEnumerable<ISPCalendarItem> dataSource, string displayFormUrl)
		: base(Guid.Empty)
	{
		base.FormUrl = displayFormUrl;
		m_dataSource = dataSource;
	}

	public override IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string scope, Dictionary<string, string> entityInfo)
	{
		return m_dataSource;
	}
}
