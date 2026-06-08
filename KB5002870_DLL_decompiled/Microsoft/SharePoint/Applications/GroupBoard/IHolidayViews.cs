using System.Collections.Generic;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal interface IHolidayViews
{
	IEnumerable<HolidayView> Views { get; }
}
