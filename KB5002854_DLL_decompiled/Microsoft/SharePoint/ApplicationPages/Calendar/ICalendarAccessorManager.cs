using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal interface ICalendarAccessorManager
{
	IEnumerable<Guid> AllAccessorIDs { get; }

	IEnumerable<Guid> AvailableAccessorIDs { get; }

	IEnumerable<Guid> ExcludeAccessorIDs { get; }

	bool AggregationEnabled { get; }

	bool CanUserManageAggregation { get; }

	ICalendarAccessor CreateAccessor(string type);

	void RemoveAccessor(Guid id);

	ICalendarAccessor GetAccessorByID(Guid id);

	void UpdateExcludeAccessorIDs(IEnumerable<Guid> excludes);

	void SaveAccessors();
}
