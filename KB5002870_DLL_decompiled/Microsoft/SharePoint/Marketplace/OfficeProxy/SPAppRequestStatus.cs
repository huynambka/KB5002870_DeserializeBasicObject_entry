using System;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

[Flags]
internal enum SPAppRequestStatus
{
	NewRequest = 1,
	Pending = 2,
	Approved = 4,
	Declined = 8,
	Canceled = 0x10,
	ApproveClosed = 0x20,
	DeclineClosed = 0x40,
	PendingPermission = 0x80
}
