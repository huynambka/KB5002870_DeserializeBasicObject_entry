namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrSuspendResumeSource
{
	APPLY = 4,
	CAPTURE = 3,
	Count = 9,
	NULL = -1,
	PARTNER = 1,
	REDO = 2,
	RESTART = 5,
	REVALIDATION = 7,
	UNDO = 6,
	USER = 0,
	XRFUPDATE = 8
}
