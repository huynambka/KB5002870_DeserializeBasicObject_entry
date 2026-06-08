using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class DefaultCalendarListAccessor : CalendarListAccessor
{
	public DefaultCalendarListAccessor(SPView view)
		: base(Guid.Empty)
	{
		SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
		base.TargetList = view.ParentList;
		base.TargetView = view;
		base.Settings = regionalSettings;
		base.FormUrl = base.TargetList.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl;
	}

	public override IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string scope, Dictionary<string, string> entityInfo)
	{
		return RetrieveFromObjectModel(scope, selectedDate, entityInfo).Cast<ISPCalendarItem>();
	}
}
