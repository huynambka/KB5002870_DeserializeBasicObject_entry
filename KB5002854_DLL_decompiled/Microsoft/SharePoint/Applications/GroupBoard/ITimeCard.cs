using System;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal interface ITimeCard
{
	string Now { get; }

	string DefaultBreakTime { get; }

	string DefaultViewUrl { get; }

	SPItem GetItem(DateTime date);

	SPItem CreateItem(DateTime date);

	bool ItemCreated(DateTime date);

	void Setup();

	bool IsHoliday(DateTime date);

	bool DoesUserHavePermission();
}
