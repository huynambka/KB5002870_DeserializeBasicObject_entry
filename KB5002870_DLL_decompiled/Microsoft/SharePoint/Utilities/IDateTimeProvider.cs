using System;

namespace Microsoft.SharePoint.Utilities;

internal interface IDateTimeProvider
{
	DateTime UtcNow { get; }

	DateTime Now { get; }
}
