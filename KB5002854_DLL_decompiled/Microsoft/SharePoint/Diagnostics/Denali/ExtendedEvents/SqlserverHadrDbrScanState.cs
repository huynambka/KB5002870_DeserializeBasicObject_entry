namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrDbrScanState
{
	AcceptingLog = 6,
	Count = 7,
	SendingLog = 5,
	SendWatermark = 2,
	Uninitialized = 0,
	WaitForRedo = 4,
	WaitForUndo = 3,
	WaitForWatermark = 1
}
