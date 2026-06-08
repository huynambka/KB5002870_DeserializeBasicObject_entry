using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal interface ICalendarAccessor
{
	Guid Id { get; }

	string Title { get; set; }

	string Description { get; set; }

	string Color { get; set; }

	string AccessorType { get; set; }

	string LinkUrl { get; set; }

	Dictionary<string, string> Properties { get; }

	bool ShowAlways { get; set; }

	string GetFormUrl();

	IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string viewType, Dictionary<string, string> entityInfo);

	void AfterLoad();

	void BeforeUpdate();
}
