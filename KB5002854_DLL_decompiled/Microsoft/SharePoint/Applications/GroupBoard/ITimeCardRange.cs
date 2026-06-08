using System;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal interface ITimeCardRange
{
	DateTime StartDate { get; }

	DateTime EndDate { get; }
}
