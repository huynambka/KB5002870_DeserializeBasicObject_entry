using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[Obsolete("This member is obsolete.", false)]
[SubsetCallableIncludeObsoleteMember]
[SubsetCallableType]
public enum SPFileConversionResult
{
	Success,
	AlreadyCompleted,
	Pending,
	AccessDenied,
	NotAvailable,
	Blocked,
	BackendUnavailable,
	Failure
}
