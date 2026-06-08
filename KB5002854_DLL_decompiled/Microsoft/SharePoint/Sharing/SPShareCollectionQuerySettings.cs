using System;

namespace Microsoft.SharePoint.Sharing;

[Flags]
internal enum SPShareCollectionQuerySettings
{
	ActiveShares = 1,
	InactiveShares = 2,
	DeletedShares = 4,
	ActiveSharesOnly = 1,
	ActiveAndInactiveShares = 3,
	ActiveInactiveAndDeletedShares = 7
}
